using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Komfort.Data;
using Komfort.Models;
using Komfort.Services;

namespace Komfort.Views
{
    public partial class MainWindow : Window
    {
        private readonly ProductRepository repository = new ProductRepository();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                List<Product> products = repository.GetProducts();
                ProductsItemsControl.ItemsSource = products;
                CountTextBlock.Text = "Всего позиций: " + products.Count;

                if (products.Count == 0)
                {
                    EmptyTextBlock.Visibility = Visibility.Visible;
                }
                else
                {
                    EmptyTextBlock.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception exception)
            {
                MessageService.ShowError(
                    this,
                    "Не удалось загрузить список продукции из базы данных. " +
                    "Убедитесь, что файл Data\\Komfort.db находится рядом с программой, и перезапустите приложение.\n\n" +
                    "Подробности: " + exception.Message);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow(null);
        }

        private void ProductCard_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            // Нажатие на кнопку «Цеха производства» внутри карточки не должно открывать редактирование
            if (IsInsideButton(e.OriginalSource as DependencyObject))
            {
                return;
            }

            FrameworkElement card = sender as FrameworkElement;
            Product product = card == null ? null : card.DataContext as Product;

            if (product != null)
            {
                OpenEditWindow(product);
            }
        }

        private void WorkshopsButton_Click(object sender, RoutedEventArgs e)
        {
            FrameworkElement button = sender as FrameworkElement;
            Product product = button == null ? null : button.DataContext as Product;

            if (product == null)
            {
                return;
            }

            WorkshopsWindow workshopsWindow = new WorkshopsWindow(repository, product);
            workshopsWindow.Owner = this;
            workshopsWindow.ShowDialog();
        }

        private void OpenEditWindow(Product listProduct)
        {
            Product productToEdit = null;

            if (listProduct != null)
            {
                try
                {
                    // Данные для редактирования берём из БД заново, а не из списка на экране
                    productToEdit = repository.GetProductById(listProduct.ProductId);
                }
                catch (Exception exception)
                {
                    MessageService.ShowError(
                        this,
                        "Не удалось загрузить данные продукта из базы данных. Повторите попытку.\n\n" +
                        "Подробности: " + exception.Message);
                    return;
                }

                if (productToEdit == null)
                {
                    MessageService.ShowWarning(
                        this,
                        "Выбранный продукт больше не существует в базе данных. Список продукции будет обновлён.");
                    LoadProducts();
                    return;
                }
            }

            ProductEditWindow editWindow = new ProductEditWindow(repository, productToEdit);
            editWindow.Owner = this;
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                LoadProducts();
            }
        }

        private static bool IsInsideButton(DependencyObject element)
        {
            while (element != null)
            {
                if (element is Button)
                {
                    return true;
                }

                if (element is Visual)
                {
                    element = VisualTreeHelper.GetParent(element);
                }
                else
                {
                    element = LogicalTreeHelper.GetParent(element);
                }
            }

            return false;
        }
    }
}
