using SuperMarket.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Factories
{
    internal class DefaultInventoryFactory
    {
        private static readonly Lazy<DefaultInventoryFactory> _instance = new( () => new DefaultInventoryFactory() );
        public static readonly DefaultInventoryFactory Instance = _instance.Value;

        private DefaultInventoryFactory() { }

        public ConcurrentBag<InventoryItem> CreateDefaultInventory()
        {
            ConcurrentBag<InventoryItem> inventory = new()
            {
                new InventoryItem(new Product(1001, "Milk", 6.5m, 1), new Inventory(100)),
                new InventoryItem(new Product(1002, "Cheese", 12m, 1), new Inventory(50)),
                new InventoryItem(new Product(2001, "Chocolate", 8m, 2), new Inventory(300))
            };
            return inventory;
        }

    }
}

