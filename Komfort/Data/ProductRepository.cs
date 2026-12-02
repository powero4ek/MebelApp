using System;
using System.Collections.Generic;
using System.IO;
using Komfort.Models;
using Komfort.Services;
using Microsoft.Data.Sqlite;

namespace Komfort.Data
{
    /// <summary>Доступ к базе данных SQLite (файл Data\Komfort.db рядом с программой).</summary>
    public class ProductRepository
    {
        private readonly string connectionString;

        public ProductRepository()
        {
            string databasePath = Path.Combine(AppContext.BaseDirectory, "Data", "Komfort.db");

            SqliteConnectionStringBuilder builder = new SqliteConnectionStringBuilder();
            builder.DataSource = databasePath;
            builder.Mode = SqliteOpenMode.ReadWrite;
            connectionString = builder.ToString();
        }

        public List<Product> GetProducts()
        {
            return ReadProducts(null);
        }

        /// <summary>Возвращает продукт из БД или null, если он не найден.</summary>
        public Product GetProductById(int productId)
        {
            List<Product> products = ReadProducts(productId);

            if (products.Count == 0)
            {
                return null;
            }

            return products[0];
        }

        public List<ReferenceItem> GetProductTypes()
        {
            return ReadReference("SELECT product_type_id, product_type_name FROM product_type ORDER BY product_type_name");
        }

        public List<ReferenceItem> GetMaterialTypes()
        {
            return ReadReference("SELECT material_type_id, material_type_name FROM material_type ORDER BY material_type_name");
        }

        public List<WorkshopLoad> GetWorkshopsByProduct(int productId)
        {
            List<WorkshopLoad> workshops = new List<WorkshopLoad>();

            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    @"SELECT w.workshop_name, w.workshop_staff_count, pw.manufacturing_time_hours
                      FROM product_workshop pw
                      JOIN workshop w ON w.workshop_id = pw.workshop_id
                      WHERE pw.product_id = $productId
                      ORDER BY w.workshop_id";
                command.Parameters.AddWithValue("$productId", productId);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        WorkshopLoad workshop = new WorkshopLoad();
                        workshop.WorkshopName = reader.GetString(0);
                        workshop.StaffCount = reader.GetInt32(1);
                        workshop.TimeHours = reader.GetDouble(2);
                        workshops.Add(workshop);
                    }
                }
            }

            return workshops;
        }

        public void AddProduct(Product product)
        {
            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    @"INSERT INTO product
                        (product_article, product_type_id, product_name, product_min_partner_price, material_type_id)
                      VALUES
                        ($article, $productTypeId, $name, $price, $materialTypeId)";
                FillProductParameters(command, product);
                command.ExecuteNonQuery();
            }
        }

        public void UpdateProduct(Product product)
        {
            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    @"UPDATE product
                      SET product_article = $article,
                          product_type_id = $productTypeId,
                          product_name = $name,
                          product_min_partner_price = $price,
                          material_type_id = $materialTypeId
                      WHERE product_id = $productId";
                FillProductParameters(command, product);
                command.Parameters.AddWithValue("$productId", product.ProductId);

                int affectedRows = command.ExecuteNonQuery();

                if (affectedRows == 0)
                {
                    throw new InvalidOperationException("Редактируемый продукт не найден в базе данных.");
                }
            }
        }

        /// <summary>Коэффициент типа продукции или null, если такого типа нет.</summary>
        public double? GetProductTypeCoefficient(int productTypeId)
        {
            return ReadNullableDouble(
                "SELECT product_type_coefficient FROM product_type WHERE product_type_id = $id",
                productTypeId);
        }

        /// <summary>Процент потерь сырья или null, если такого типа материала нет.</summary>
        public double? GetMaterialLossPercent(int materialTypeId)
        {
            return ReadNullableDouble(
                "SELECT material_type_loss_percent FROM material_type WHERE material_type_id = $id",
                materialTypeId);
        }

        private SqliteConnection OpenConnection()
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            // В SQLite проверка внешних ключей включается отдельно для каждого соединения
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = "PRAGMA foreign_keys = ON;";
                command.ExecuteNonQuery();
            }

            return connection;
        }

        private List<Product> ReadProducts(int? productId)
        {
            List<Product> products = new List<Product>();
            Dictionary<int, List<double>> workshopTimes;

            using (SqliteConnection connection = OpenConnection())
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        @"SELECT p.product_id, p.product_article, p.product_type_id, t.product_type_name,
                                 p.product_name, p.product_min_partner_price, p.material_type_id, m.material_type_name
                          FROM product p
                          JOIN product_type t ON t.product_type_id = p.product_type_id
                          JOIN material_type m ON m.material_type_id = p.material_type_id
                          WHERE ($productId IS NULL OR p.product_id = $productId)
                          ORDER BY p.product_id";

                    object productIdValue = DBNull.Value;

                    if (productId.HasValue)
                    {
                        productIdValue = productId.Value;
                    }

                    command.Parameters.AddWithValue("$productId", productIdValue);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product();
                            product.ProductId = reader.GetInt32(0);
                            product.Article = reader.GetInt32(1);
                            product.ProductTypeId = reader.GetInt32(2);
                            product.ProductTypeName = reader.GetString(3);
                            product.Name = reader.GetString(4);
                            product.MinPartnerPrice = (decimal)Math.Round(reader.GetDouble(5), 2);
                            product.MaterialTypeId = reader.GetInt32(6);
                            product.MaterialTypeName = reader.GetString(7);
                            products.Add(product);
                        }
                    }
                }

                workshopTimes = ReadWorkshopTimes(connection);
            }

            foreach (Product product in products)
            {
                List<double> productTimes;

                if (!workshopTimes.TryGetValue(product.ProductId, out productTimes))
                {
                    productTimes = new List<double>();
                }

                product.ManufacturingTimeHours = ProductionCalculator.CalculateManufacturingTimeHours(productTimes);
            }

            return products;
        }

        private static Dictionary<int, List<double>> ReadWorkshopTimes(SqliteConnection connection)
        {
            Dictionary<int, List<double>> workshopTimes = new Dictionary<int, List<double>>();

            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT product_id, manufacturing_time_hours FROM product_workshop";

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productId = reader.GetInt32(0);
                        double hours = reader.GetDouble(1);

                        if (!workshopTimes.ContainsKey(productId))
                        {
                            workshopTimes[productId] = new List<double>();
                        }

                        workshopTimes[productId].Add(hours);
                    }
                }
            }

            return workshopTimes;
        }

        private List<ReferenceItem> ReadReference(string sql)
        {
            List<ReferenceItem> items = new List<ReferenceItem>();

            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ReferenceItem item = new ReferenceItem();
                        item.Id = reader.GetInt32(0);
                        item.Name = reader.GetString(1);
                        items.Add(item);
                    }
                }
            }

            return items;
        }

        private double? ReadNullableDouble(string sql, int id)
        {
            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                command.Parameters.AddWithValue("$id", id);

                object result = command.ExecuteScalar();

                if (result == null || result is DBNull)
                {
                    return null;
                }

                return Convert.ToDouble(result);
            }
        }

        private static void FillProductParameters(SqliteCommand command, Product product)
        {
            command.Parameters.AddWithValue("$article", product.Article);
            command.Parameters.AddWithValue("$productTypeId", product.ProductTypeId);
            command.Parameters.AddWithValue("$name", product.Name);
            command.Parameters.AddWithValue("$price", (double)product.MinPartnerPrice);
            command.Parameters.AddWithValue("$materialTypeId", product.MaterialTypeId);
        }
    }
}
