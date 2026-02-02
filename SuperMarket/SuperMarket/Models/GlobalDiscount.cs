using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Models
{
    internal class GlobalDiscount : Discount
    {
        private readonly decimal _minTotalSum;
        private readonly decimal _discountSum;
        public GlobalDiscount(int id, DateTime expiration, decimal discountSum, decimal minTotalSum = 0) : base(id, expiration)
        {
            _discountSum = discountSum;
            _minTotalSum = minTotalSum;
        }

        public override decimal CalculateDiscount(ShoppingCart shoppingCart)
        {
            var total = shoppingCart.Items.Sum(i => i.Product.Price * i.Quantity);
            return total > _minTotalSum ? _discountSum :0;

        }
    }
}
