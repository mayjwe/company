using company.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Services
{
    internal class Validator
    {
        public (bool isValid, List<string> errors) ProductValidator(product product)
        {
            List<string> errors = new List<string>();

            if (product.title_product == null ||product.title_product.Length < 2 || product.title_product.Length > 100)
                errors.Add("Название должно содержать от 2 да 100 символов");

            if (product.id_product_type == 0)
                errors.Add("Выберите тип продукта");

            if (product.min_cost_for_partner <= 0 || product.min_cost_for_partner >= 100000000)
                errors.Add("Укажите минимальную стоимость для партнера");

            if (product.roll_width_metre <= 0 || product.roll_width_metre >= 100)
                errors.Add("Укажите ширину рулона");

            return (errors.Count == 0, errors);
        }
    }
}