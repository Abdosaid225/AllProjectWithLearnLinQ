using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SuperMarketsystem1
{
    public class CustomerClass
    {
        public int CustomerId { get; set; }
        public string NameCustomer { get; set; }

        public List<ProductClass> cart = new List<ProductClass>();

        public void AddToCart(ProductClass p)
        {
            cart.Add(p);
            Console.WriteLine($"{p.NameProduct} added to {NameCustomer}'s cart");
        }


    }

}
