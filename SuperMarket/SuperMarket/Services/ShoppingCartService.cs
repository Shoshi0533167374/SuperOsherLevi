using SuperMarket.Models;
using System;
using System.Linq;

namespace SuperMarket.Services
{
    internal class ShoppingCartService
    {
        private readonly InventoryService _inventoryService;

        private static readonly Lazy<ShoppingCartService> _instance = new(
            () => new ShoppingCartService(InventoryService.Instance));

        public static ShoppingCartService Instance => _instance.Value;

        private ShoppingCartService(InventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        public void AddToCart(ShoppingCart cart, Product product, int quantity)
        {
            if (_inventoryService.CanReserve(product.SKU, quantity))
            {
                cart.AddProduct(product, quantity);
                _inventoryService.Reserve(product.SKU, quantity);
            }
            else
            {
                throw new InvalidOperationException("Not enough stock");
            }
        }

        public void RemoveProduct(ShoppingCart cart, int sku)
        {
            var item = cart.Items.FirstOrDefault(i => i.Product.SKU == sku);
            if (item == null) return;

            cart.RemoveProduct(sku);
            _inventoryService.Release(sku, item.Quantity);
        }

        public void ChangeQuantity(ShoppingCart cart, int sku, int delta)
        {
            var item = cart.Items.First(i => i.Product.SKU == sku);

            if (delta > 0)
            {
                if (!_inventoryService.CanReserve(sku, delta))
                    throw new InvalidOperationException("Not enough stock");

                item.ChangeQuantity(delta);
                _inventoryService.Reserve(sku, delta);
            }
            else if (delta < 0)
            {
                int decrease = -delta;

                if (item.Quantity < decrease)
                    throw new InvalidOperationException("Cannot decrease more than exists");

                if (item.Quantity == decrease)
                {
                    cart.RemoveProduct(sku);
                }
                else
                {
                    item.ChangeQuantity(delta);
                }

                _inventoryService.Release(sku, decrease);
            }
        }

        public void Clear(ShoppingCart cart)
        {
            foreach (var item in cart.Items)
            {
                _inventoryService.Release(item.Product.SKU, item.Quantity);
            }
            cart.Clear();
        }
    }
}
