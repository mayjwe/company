using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using company.Model;
using company.Services;

namespace company.Pages
{
    public partial class EditAddProduct : Page
    {
        product _product = new product();
        bool newProduct = true;

        public EditAddProduct(product product)
        {
            InitializeComponent();

            if (product != null)
            {
                _product = product;
                newProduct = false;
                tbArticle.IsEnabled = false;
                btnDelete.Visibility = Visibility.Visible;
                btnMaterials.Visibility = Visibility.Visible;
            }
            else
            {
                btnMaterials.Visibility = Visibility.Collapsed;
            }

            var typesProduct = company_productionEntities.GetContext().product_type.ToList();
            cbTypeProduct.ItemsSource = typesProduct;

            DataContext = _product;
        }

        private void btnMaterials_Click(object sender, RoutedEventArgs e)
        {
            if (SaveChanges(false))
            {
                NavigationService.Navigate(new ListMaterials(_product));
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveChanges(true);
        }

        private bool SaveChanges(bool showSuccessMessage)
        {
            var context = company_productionEntities.GetContext();

            Validator validator = new Validator();
            var (isValid, errors) = validator.ProductValidator(_product);

            if (!isValid)
            {
                MessageBox.Show(string.Join("\n", errors), "Ошибки валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            try
            {
                if (newProduct)
                {
                    var productInDb = context.product.FirstOrDefault(p => p.article == _product.article);
                    if (productInDb == null)
                    {
                        context.product.Add(_product);
                        context.SaveChanges();
                        if (showSuccessMessage)
                        {
                            MessageBox.Show("Продукт создан!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                            NavigationService.GoBack();
                        }
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Продукт с указанным артикулом уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
                else
                {
                    var productInDb = context.product.FirstOrDefault(p => p.article == _product.article);
                    if (productInDb != null)
                    {
                        productInDb.title_product = _product.title_product;
                        productInDb.id_product_type = _product.id_product_type;
                        productInDb.min_cost_for_partner = _product.min_cost_for_partner;
                        productInDb.roll_width_metre = _product.roll_width_metre;

                        context.SaveChanges();
                        if (showSuccessMessage)
                        {
                            MessageBox.Show("Данные сохранены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Продукт не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var context = company_productionEntities.GetContext();

            try
            {
                if (MessageBox.Show($"Вы действительно хотите удалить продукт: {_product.title_product}?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    context.product.Remove(_product);
                    context.SaveChanges();
                    MessageBox.Show("Продукт удален!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.GoBack();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
            {
                MessageBox.Show($"Ошибка при удалении: Возможно, продукт связан с другими записями.\n{dbEx.InnerException?.Message}", "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}