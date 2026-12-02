using System;
using System.Collections.Generic;
using System.Windows;
using Komfort.Data;
using Komfort.Models;
using Komfort.Services;

namespace Komfort.Views
{
    public partial class WorkshopsWindow : Window
    {
        public WorkshopsWindow(ProductRepository repository, Product product)
        {
            InitializeComponent();

            ProductTextBlock.Text = product.TitleText + " (артикул " + product.Article + ")";
            TotalTextBlock.Text = "Общее время изготовления: " + product.ManufacturingTimeHours + " ч";

            try
            {
                List<WorkshopLoad> workshops = repository.GetWorkshopsByProduct(product.ProductId);
                WorkshopsDataGrid.ItemsSource = workshops;

                if (workshops.Count == 0)
                {
                    EmptyTextBlock.Visibility = Visibility.Visible;
                }
            }
            catch (Exception exception)
            {
                EmptyTextBlock.Text = "Не удалось загрузить список цехов.";
                EmptyTextBlock.Visibility = Visibility.Visible;

                // Окно ещё не показано, поэтому сообщение выводим без владельца
                MessageBox.Show(
                    "Не удалось получить список цехов из базы данных. Вернитесь назад и повторите попытку.\n\n" +
                    "Подробности: " + exception.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
