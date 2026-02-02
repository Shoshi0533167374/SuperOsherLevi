using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Models
{
    internal class ShoppingCartItem
    {
        public Product Product { get; }
        public int Quantity { get; private set; }

        public ShoppingCartItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        public void ChangeQuantity(int delta)
        {
            if (Quantity + delta <= 0)
            {
                throw new InvalidOperationException("Invalid quantity");
            }
            Quantity += delta;
        }

        public override string ToString()
        {
            return $"{Product.Name}: {Quantity}";
        }

    }
}

