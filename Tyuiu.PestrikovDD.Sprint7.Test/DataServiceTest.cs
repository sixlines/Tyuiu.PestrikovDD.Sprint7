using Xunit;
using Tyuiu.PestrikovDD.Sprint7.Lib;

namespace Tyuiu.PestrikovDD.Sprint7.Test
{
    public class DataServiceTest
    {
        [Fact]
        public void TestAddProduct_PDD()
        {
            DataService service = new DataService();
            var product = new DataService.Product_PDD
            {
                ProductCode = 1,
                ProductName = "Test",
                QuantityInStock = 10,
                UnitPrice = 1000,
                Description = "Test"
            };

            service.AddProduct(product);
            var products = service.GetAllProducts();

            Assert.Single(products);
            Assert.Equal("Test", products[0].ProductName);
        }

        [Fact]
        public void TestSearchProducts_PDD()
        {
            DataService service = new DataService();

            service.AddProduct(new DataService.Product_PDD { ProductName = "Monitor", Description = "Test" });
            service.AddProduct(new DataService.Product_PDD { ProductName = "Keyboard", Description = "Test" });

            var results = service.SearchProducts("key");

            Assert.Single(results);
            Assert.Equal("Keyboard", results[0].ProductName);
        }

        [Fact]
        public void TestStatistics_PDD()
        {
            DataService service = new DataService();

            service.AddProduct(new DataService.Product_PDD { QuantityInStock = 5, UnitPrice = 100 });
            service.AddProduct(new DataService.Product_PDD { QuantityInStock = 3, UnitPrice = 200 });

            var stats = service.GetStatistics();

            Assert.Equal(2, stats["Всего товаров"]);
            Assert.Equal(1100m, stats["Общая стоимость"]);
            Assert.Equal(150m, stats["Средняя цена"]);
        }
    }
}