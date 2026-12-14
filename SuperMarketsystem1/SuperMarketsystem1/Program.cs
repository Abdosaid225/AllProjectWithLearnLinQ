using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarketsystem1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SuperMarket Market = new SuperMarket();

            Market.AddProduct(new ProductClass { IdProduct = 1, NameProduct = "Apple", PriceProduct = 50, QuantityProduct = 100, CategoryProduct = "Fruit" });
            Market.AddProduct(new ProductClass { IdProduct = 2, NameProduct = "Banana", PriceProduct = 30, QuantityProduct = 150, CategoryProduct = "Fruit" });
            Market.AddProduct(new ProductClass { IdProduct = 3, NameProduct = "Orange", PriceProduct = 40, QuantityProduct = 120, CategoryProduct = "Fruit" }); 

            Market.AddProduct(new ProductClass { IdProduct = 4, NameProduct = "Milk", PriceProduct = 80, QuantityProduct = 50, CategoryProduct = "Dairy" });
            Market.AddProduct(new ProductClass { IdProduct = 5, NameProduct = "Cheese", PriceProduct = 120, QuantityProduct = 30, CategoryProduct = "Dairy" });
            Market.AddProduct(new ProductClass { IdProduct = 6, NameProduct = "Yogurt", PriceProduct = 90, QuantityProduct = 40, CategoryProduct = "Dairy" });

            Console.WriteLine("Expensive Products:");
            foreach (var product in Market.GetExpensiveProducts())
            {
                Console.WriteLine($"- {product.NameProduct}: ${product.PriceProduct}");
            }

            Console.WriteLine("\nProducts sorted by price:");
            foreach (var product in Market.GetProductsSortByPrice())
            {
                Console.WriteLine($"- {product.NameProduct}: ${product.PriceProduct}");
            }

            Console.WriteLine("\nProducts sorted by category and then by price (descending):");
            foreach (var product in Market.GetProductsSorted())
            {
                Console.WriteLine($"- {product.NameProduct}: ${product.PriceProduct} ({product.CategoryProduct})");
            }

            Console.WriteLine($"\nTotal value of all products: ${Market.GetTotalValue()}");
            Console.WriteLine($"Average price of products: ${Market.GetAvaragePrice()}");
            Console.WriteLine($"Number of products: {Market.GetProductCount()}");

            Console.WriteLine("\nAll product names:");
            foreach (var name in Market.GetAllProductNames())
            {
                Console.WriteLine($"- {name}");
            }
        }
    }
}
