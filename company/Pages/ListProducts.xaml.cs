using company.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace company.Pages
{
    public partial class ListProducts : Page
    {
        public ListProducts()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            var products = company_productionEntities.GetContext().product.ToList();
            LViewProduct.ItemsSource = products;
            DataContext = this;
        }

        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditAddProduct(null));
        }

        private void LViewProduct_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LViewProduct.SelectedItem is product selectedProduct)
            {
                if (selectedProduct != null)
                {
                    NavigationService.Navigate(new EditAddProduct(selectedProduct));
                }
                else
                {
                    MessageBox.Show($"Продукт не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var context = company_productionEntities.GetContext();
            if (Visibility == Visibility.Visible)
            {
                context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                LoadProducts();
            }
        }
    }
}