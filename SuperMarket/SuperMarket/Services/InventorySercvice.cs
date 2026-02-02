using SuperMarket.DTOs;
using SuperMarket.Factories;
using SuperMarket.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Services
{
    internal class InventoryService
    {
        private readonly ConcurrentBag<InventoryItem> _inventory;
        public event EventHandler<ProductOutOfStockEventArgs>? ProductOutOfStock;

        private static readonly Lazy<InventoryService> _instance = new(
            () => new InventoryService(DefaultInventoryFactory.Instance.CreateDefaultInventory()));
        public static readonly InventoryService Instance = _instance.Value;

        private InventoryService(ConcurrentBag<InventoryItem> inventory)
        {
            _inventory = inventory;
        }

        public InventoryItem GetItem(int sku)
        {
            return _inventory.First(i => i.Product.SKU == sku);
        }

        public bool CanReserve(int sku, int quantity)
        {
            return GetItem(sku).Inventory.HasAvailable(quantity);
        }

        public void Reserve(int sku, int quantity)
        {
            GetItem(sku).Inventory.Commit(quantity);
        }

        public void Release(int sku, int quantity)
        {
            GetItem(sku).Inventory.Release(quantity);
        }

        public void Sell(int sku, int quantity)
        {
            InventoryItem item = GetItem(sku);
            item.Inventory.Sell(quantity);
            lock (item.Sync)
            {
                if (item.Inventory.IsEmpty() && !item.OutOfStockNotified)
                {
                    item.OutOfStockNotified = true;

                    ProductOutOfStock?.Invoke(
                        this,
                        new ProductOutOfStockEventArgs(item.Product));
                }
            }
        }
    }
}
