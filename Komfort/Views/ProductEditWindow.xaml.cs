using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Komfort.Data;
using Komfort.Models;
using Komfort.Services;

namespace Komfort.Views
{
    public partial class ProductEditWindow : Window
    {
        private const decimal MaxPrice = 99999999.99m;

        private readonly ProductRepository repository;
        private readonly Product editedProduct;
        private bool hasUnsavedChanges;

        /// <summary>true, если данные были сохранены в базу (главное окно обновит список).</summary>
        public bool IsSaved { get; private set; }

        /// <param name="product">Редактируемый продукт; null — режим добавления нового продукта.</param>
        public ProductEditWindow(ProductRepository repository, Product product)
        {
            InitializeComponent();

            this.repository = repository;
            editedProduct = product;

            if (product == null)
            {
                Title = "Комфорт — Добавление продукции";
                HeaderTextBlock.Text = "Добавление продукции";
            }
            else
            {
                Title = "Комфорт — Редактирование продукции";
                HeaderTextBlock.Text = "Редактирование продукции";
            }

            LoadReferences();

            if (product != null)
            {
                FillForm(product);
                LoadWorkshops(product);
            }

            // Заполнение полей программно не считается изменением со стороны пользователя
            hasUnsavedChanges = false;
        }

        private void LoadReferences()
        {
            try
            {
                ProductTypeComboBox.ItemsSource = repository.GetProductTypes();
                MaterialComboBox.ItemsSource = repository.GetMaterialTypes();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось загрузить справочники типов продукции и материалов из базы данных. " +
                    "Вернитесь назад и повторите попытку.\n\nПодробности: " + exception.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void FillForm(Product product)
        {
            ArticleTextBox.Text = product.Article.ToString(CultureInfo.InvariantCulture);
            ProductTypeComboBox.SelectedValue = product.ProductTypeId;
            NameTextBox.Text = product.Name;
            PriceTextBox.Text = product.MinPartnerPrice.ToString("0.00", AppCulture.Russian);
            MaterialComboBox.SelectedValue = product.MaterialTypeId;
        }

        private void LoadWorkshops(Product product)
        {
            try
            {
                List<WorkshopLoad> workshops = repository.GetWorkshopsByProduct(product.ProductId);
                WorkshopsDataGrid.ItemsSource = workshops;
                TotalTimeTextBlock.Text = "Общее время изготовления: " + product.ManufacturingTimeHours + " ч";
                WorkshopsPanel.Visibility = Visibility.Visible;
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось загрузить список цехов для этой продукции. Остальные поля доступны для редактирования.\n\n" +
                    "Подробности: " + exception.Message,
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void TextField_TextChanged(object sender, TextChangedEventArgs e)
        {
            hasUnsavedChanges = true;
        }

        private void ComboField_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            hasUnsavedChanges = true;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (IsSaved || !hasUnsavedChanges)
            {
                return;
            }

            bool closeWithoutSaving = MessageService.Confirm(
                this,
                "Внесённые изменения не сохранены и будут потеряны. Вернуться к списку без сохранения?");

            if (!closeWithoutSaving)
            {
                e.Cancel = true;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Product product;

            if (!TryReadForm(out product))
            {
                return;
            }

            if (editedProduct != null)
            {
                bool confirmed = MessageService.Confirm(
                    this,
                    "Данные продукта «" + editedProduct.Name + "» будут перезаписаны без возможности отмены. Сохранить изменения?");

                if (!confirmed)
                {
                    return;
                }

                product.ProductId = editedProduct.ProductId;
            }

            try
            {
                if (editedProduct == null)
                {
                    repository.AddProduct(product);
                }
                else
                {
                    repository.UpdateProduct(product);
                }
            }
            catch (Exception exception)
            {
                MessageService.ShowError(
                    this,
                    "Не удалось сохранить данные в базе данных. Проверьте введённые значения и повторите попытку.\n\n" +
                    "Подробности: " + exception.Message);
                return;
            }

            IsSaved = true;
            MessageService.ShowInformation(this, "Данные о продукции успешно сохранены.");
            DialogResult = true;
        }

        /// <summary>Проверяет поля формы; при ошибке показывает понятное сообщение и ставит курсор в нужное поле.</summary>
        private bool TryReadForm(out Product product)
        {
            product = null;

            string articleText = ArticleTextBox.Text.Trim();

            if (articleText.Length == 0)
            {
                return Fail("Не заполнен артикул. Введите артикул продукции — целое число, например 1549922.", ArticleTextBox);
            }

            int article;

            if (!Regex.IsMatch(articleText, @"^\d+$") || !int.TryParse(articleText, NumberStyles.None, CultureInfo.InvariantCulture, out article) || article <= 0)
            {
                return Fail("Артикул указан неверно. Он должен состоять только из цифр и быть больше нуля (не более 2147483647).", ArticleTextBox);
            }

            if (ProductTypeComboBox.SelectedValue == null)
            {
                return Fail("Не выбран тип продукта. Выберите тип из выпадающего списка.", ProductTypeComboBox);
            }

            string name = NameTextBox.Text.Trim();

            if (name.Length == 0)
            {
                return Fail("Не заполнено наименование. Введите название продукта.", NameTextBox);
            }

            decimal price;
            string priceError = ValidatePrice(PriceTextBox.Text, out price);

            if (priceError != null)
            {
                return Fail(priceError, PriceTextBox);
            }

            if (MaterialComboBox.SelectedValue == null)
            {
                return Fail("Не выбран основной материал. Выберите материал из выпадающего списка.", MaterialComboBox);
            }

            product = new Product();
            product.Article = article;
            product.ProductTypeId = (int)ProductTypeComboBox.SelectedValue;
            product.Name = name;
            product.MinPartnerPrice = price;
            product.MaterialTypeId = (int)MaterialComboBox.SelectedValue;

            return true;
        }

        /// <summary>Возвращает текст ошибки или null, если стоимость корректна.</summary>
        private static string ValidatePrice(string priceText, out decimal price)
        {
            price = 0;
            string text = priceText.Trim();

            if (text.Length == 0)
            {
                return "Не заполнена минимальная стоимость для партнера. Введите число, например 12500,50.";
            }

            if (text.StartsWith("-"))
            {
                return "Стоимость не может быть отрицательной. Введите значение 0 или больше.";
            }

            // Допускаем и запятую, и точку; не более двух знаков после разделителя
            if (!Regex.IsMatch(text, @"^\d+([.,]\d{1,2})?$"))
            {
                return "Стоимость указана неверно. Используйте только цифры и не более двух знаков после запятой, например 12500,50.";
            }

            string normalized = text.Replace(',', '.');

            if (!decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price) || price > MaxPrice)
            {
                return "Стоимость слишком велика. Максимально допустимое значение — 99 999 999,99 руб.";
            }

            return null;
        }

        private bool Fail(string message, Control fieldToFocus)
        {
            MessageService.ShowWarning(this, message);
            fieldToFocus.Focus();
            return false;
        }
    }
}
