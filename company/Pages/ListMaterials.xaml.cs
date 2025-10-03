using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using company.Model;

namespace company.Pages
{
    /// <summary>
    /// Логика взаимодействия для ListMaterials.xaml
    /// </summary>
    public partial class ListMaterials : Page
    {

        material selectedMaterial = null;
        product_materials selectedProductMaterial = new product_materials();

        public ListMaterials(product product)
        {
            InitializeComponent();

            tblProduct.Text = $"Выбранный продукт: {product.title_product}";

            var productMaterials = company_productionEntities.GetContext().product_materials.Where(pm => pm.article == product.article).ToList();
            LViewMaterial.ItemsSource = productMaterials;

            DataContext = productMaterials;
        }

        private void btnChoose_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            var item = button.DataContext;

            if (item is product_materials productMaterial)
            {
                selectedProductMaterial = productMaterial;
                var material = company_productionEntities.GetContext().material.FirstOrDefault(m => m.id_material == productMaterial.id_material);
                selectedMaterial = material;
                tblMaterial.Text = $"Выбранный материал: {selectedMaterial.title_material}";
                if (int.TryParse(tbProductQuantity.Text, out int productQuantity))
                {
                    if (selectedMaterial != null)
                    {
                        tblMaterialQuantity.Text = GetQuantityMaterial(productQuantity, selectedProductMaterial.required_amount_material, selectedMaterial.material_type.percent_defective, selectedMaterial.quantity_warehouse);
                    }
                    else
                    {
                        MessageBox.Show("Выберите материал", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Этот метод рассчитывает необходимое количество материала для производства указанного количества продуктов
        // Формула расчета: (требуемое_количество_материала * количество_продукции) + (процент_брака) - (остаток_на_складе)

        public string GetQuantityMaterial(int quantityProduct, decimal requiredAmoundMaterial, decimal percentDefective, decimal quantityWarehouse)
        {
            if (quantityProduct > 0)
            {
                decimal quantityMaterial = 0;

                quantityMaterial += requiredAmoundMaterial * decimal.Parse(quantityProduct.ToString());
                quantityMaterial += quantityMaterial * percentDefective;
                quantityMaterial -= quantityWarehouse;

                return $"Количество необходимого материала: {quantityMaterial: 0.00}";
            }
            else
            {
                return "Количество необходимого материала: -1";
            }
        }

        private void tbProductQuantity_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(tbProductQuantity.Text, out int productQuantity))
            {

                if (selectedMaterial != null)
                {
                    tblMaterialQuantity.Text = GetQuantityMaterial(productQuantity, selectedProductMaterial.required_amount_material, selectedMaterial.material_type.percent_defective, selectedMaterial.quantity_warehouse);
                }
                else
                {
                    MessageBox.Show("Выберите материал", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                tblMaterialQuantity.Text = "Количество необходимого материала: -1";
            }
        }
    }
}