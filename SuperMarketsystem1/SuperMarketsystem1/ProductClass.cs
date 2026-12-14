using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarketsystem1
{
    public class ProductClass
    {
        public int IdProduct { get; set; }
        public string NameProduct { get; set; }
        public decimal PriceProduct { get; set; }
        public int QuantityProduct { get; set; }
        public string CategoryProduct { get; set; }


        public void ShowInfo()
        {
            Console.WriteLine($"Product ID: {IdProduct} = > Name: {NameProduct} = > Price: {PriceProduct} - Quantity: {QuantityProduct}");
            
        }

    }
}
