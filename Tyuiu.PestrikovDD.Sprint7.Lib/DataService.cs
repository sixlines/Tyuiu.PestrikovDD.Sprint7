using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace Tyuiu.PestrikovDD.Sprint7.Lib
{
    public class DataService
    {
        public class Product_PDD
        {
            public int ProductCode { get; set; }
            public string ProductName { get; set; }
            public int QuantityInStock { get; set; }
            public decimal UnitPrice { get; set; }
            public string Description { get; set; }
        }

        private List<Product_PDD> products;

        public DataService()
        {
            products = new List<Product_PDD>();
        }

        public void AddProduct(Product_PDD product) => products.Add(product);

        public void UpdateProduct(int index, Product_PDD product)
        {
            if (index >= 0 && index < products.Count)
                products[index] = product;
        }

        public void DeleteProduct(int index)
        {
            if (index >= 0 && index < products.Count)
                products.RemoveAt(index);
        }

        public Product_PDD GetProduct(int index) => products[index];

        public List<Product_PDD> GetAllProducts() => products;

        public List<Product_PDD> SearchProducts(string keyword)
        {
            return products.Where(p =>
                p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Product_PDD> SortProducts(bool ascending = true)
        {
            return ascending ?
                products.OrderBy(p => p.ProductName).ToList() :
                products.OrderByDescending(p => p.ProductName).ToList();
        }

        public Dictionary<string, decimal> GetStatistics()
        {
            var stats = new Dictionary<string, decimal>();

            if (products.Any())
            {
                stats["Всего товаров"] = products.Count;
                stats["Общая стоимость"] = products.Sum(p => p.QuantityInStock * p.UnitPrice);
                stats["Средняя цена"] = products.Average(p => p.UnitPrice);
                stats["Минимальная цена"] = products.Min(p => p.UnitPrice);
                stats["Максимальная цена"] = products.Max(p => p.UnitPrice);
                stats["Всего на складе"] = products.Sum(p => p.QuantityInStock);
                stats["Среднее количество"] = (decimal)products.Average(p => p.QuantityInStock);
            }

            return stats;
        }

        public void LoadProductsFromCsv(string filePath)
        {
            if (!File.Exists(filePath)) return;

            products.Clear();
            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(';');
                if (parts.Length >= 5)
                {
                    products.Add(new Product_PDD
                    {
                        ProductCode = int.Parse(parts[0]),
                        ProductName = parts[1],
                        QuantityInStock = int.Parse(parts[2]),
                        UnitPrice = decimal.Parse(parts[3]),
                        Description = parts[4]
                    });
                }
            }
        }

        public void SaveProductsToCsv(string filePath)
        {
            var lines = new List<string> { "Код;Название;Количество;Цена;Описание" };
            lines.AddRange(products.Select(p =>
                $"{p.ProductCode};{p.ProductName};{p.QuantityInStock};{p.UnitPrice};{p.Description}"));

            File.WriteAllLines(filePath, lines);
        }

        public bool ValidateProduct(Product_PDD product, out string error)
        {
            error = "";

            if (product.ProductCode <= 0)
                error = "Код товара должен быть больше 0";
            else if (string.IsNullOrWhiteSpace(product.ProductName))
                error = "Название товара обязательно";
            else if (product.QuantityInStock < 0)
                error = "Количество не может быть отрицательным";
            else if (product.UnitPrice <= 0)
                error = "Цена должна быть больше 0";

            return string.IsNullOrEmpty(error);
        }
    }
}