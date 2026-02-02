using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.DTOs
{
    internal class ProductOutOfStockEventArgs
    {
        public Product Product { get; }

        public ProductOutOfStockEventArgs(Product product)
        {
            Product = product;
        }
    }
}
