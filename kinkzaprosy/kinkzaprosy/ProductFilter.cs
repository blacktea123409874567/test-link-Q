using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kinkzaprosy
{
    public class ProductFilter
    {
        private List<Product> _products;

        public ProductFilter(List<Product> products)
        {
            _products = products;
        }

        // 1. Метод для фильтрации по диапазону цен
        public List<Product> FilterByPriceRange(decimal minPrice, decimal maxPrice)
        {
            return _products
                .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                .ToList();
        }

        // 2. Метод для фильтрации по категории
        public List<Product> FilterByCategory(string category)
        {
            return _products
                 .Where(p => p.Category == category)
                 .ToList();
        }

        // 3. Метод для поиска по части названия
        public List<Product> SearchByName(string searchTerm)
        {
            return _products
                .Where(x => x.Name.Contains(searchTerm));
        }

        // 4. Метод, который возвращает товары в наличии (Stock > 0)
        public List<Product> GetAvailableProducts()
        {
            // Ваш код здесь
        }
    }
}
