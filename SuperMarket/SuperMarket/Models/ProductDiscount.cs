using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Models
{
    internal class ProductDiscount : Discount
    {
        private readonly int _productId;
        private readonly decimal _discountSum;
        public ProductDiscount(int id, DateTime expiration, int productId, decimal discountSum) : base(id, expiration)
        {
            _productId = productId; 
            _discountSum = discountSum;
        }

        public override decimal CalculateDiscount(ShoppingCart shoppingCart)
        {
            var item = shoppingCart.Items
                .FirstOrDefault(i => i.Product.SKU == _productId);

            if (item == null)
                return 0;

            return item.Quantity * _discountSum;
        }
    }
}
