using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SuperMarket.Models
{
    internal class ShoppingCart
    {
        public int CustomerId { get; }
        private readonly List<ShoppingCartItem> _items = new();

        public IReadOnlyCollection<ShoppingCartItem> Items { get { return _items; } }

        public ShoppingCart(int customerId)
        {
            CustomerId = customerId;
        }

        public void AddProduct(Product product, int quantity)
        {
            var item = _items.FirstOrDefault(i => i.Product.SKU == product.SKU);

            if (item == null)
                _items.Add(new ShoppingCartItem(product, quantity));
            else
                item.ChangeQuantity(quantity);
        }

        public void RemoveProduct(int sku)
        {
            _items.RemoveAll(i => i.Product.SKU == sku);
        }
        public void ChangeQuantity(int sku, int delta)
        {
            var item = _items.First(i => i.Product.SKU == sku);

            if (item.Quantity + delta < 0)
                throw new InvalidOperationException("Quantity cannot be negative");

            item.ChangeQuantity(delta);
        }


        public void Clear() => _items.Clear();
    }
}

