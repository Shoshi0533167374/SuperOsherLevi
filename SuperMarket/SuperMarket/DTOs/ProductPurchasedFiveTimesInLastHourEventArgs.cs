using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.DTOs
{
    internal class ProductPurchasedFiveTimesInLastHourEventArgs : EventArgs
    {
        public Product Product { get; }

        public ProductPurchasedFiveTimesInLastHourEventArgs(Product product)
        {
            Product = product;
        }
    }
}
