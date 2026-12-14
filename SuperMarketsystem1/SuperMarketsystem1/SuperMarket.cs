using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarketsystem1
{
    public class SuperMarket
    {
        public List<ProductClass> Products { get; set; } = new List<ProductClass>();

        public List<CustomerClass> Customers { get; set; } = new List<CustomerClass>();

        public void AddProduct(ProductClass product)
        {
            Products.Add(product);
        }

        //1. Get Expensive Products - Where PriceProduct > 100
        public List<ProductClass> GetExpensiveProducts()
        {
            return Products.Where(p => p.PriceProduct > 100).ToList();
        }

        //2. Sort by category - OrderBy()
        public List<ProductClass> GetProductsSortByPrice()
        {
            return Products.OrderBy(p => p.PriceProduct).ToList();
        }

        //3. Sort by category - then price descending - orderBy + ThenByDescending()
        public List<ProductClass> GetProductsSorted()
        {
            return Products.OrderBy(p => p.CategoryProduct)
                            .ThenByDescending(p => p.PriceProduct)
                            .ToList();
        }

        //4. Get Frist product - FirstOrDefault()
        public ProductClass FindProduct(string Name)
        {
            return Products.FirstOrDefault(product => product.NameProduct == Name);
        }

        //5.Total value of all products - Sum()
        public decimal GetTotalValue()
        {
            return Products.Sum(p => p.PriceProduct * p.QuantityProduct);
        }

        //6.Average price - Average()
        public decimal GetAvaragePrice()
        {
            return Products.Average(p => p.PriceProduct);
        }

        //7.Count products - Count()
        public int GetProductCount()
        {
            return Products.Count;
        }

        //8.Get only name - Salect()
        public List<string> GetAllProductNames()
        {
            return Products.Select(p => p.NameProduct).ToList();
        }

    }
}
