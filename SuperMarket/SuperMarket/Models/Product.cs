using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Models
{
    internal class Product
    {
        public int SKU { get; }
        public string Name { get; }
        public decimal Price { get; }
        public int ProducerId { get; }

        public Product(int sku, string name, decimal price, int producerId)
        {
            SKU = sku;
            Name = name;
            Price = price;
            ProducerId = producerId;
        }
    }
}
