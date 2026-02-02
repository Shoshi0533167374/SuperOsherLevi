using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Models
{
    internal class InventoryItem
    {
        public Product Product { get; }
        public Inventory Inventory { get; }

        internal bool OutOfStockNotified;
        internal readonly object Sync = new();

        public InventoryItem(Product product, Inventory inventory)
        {
            Product = product;
            Inventory = inventory;
        }
    }
}
