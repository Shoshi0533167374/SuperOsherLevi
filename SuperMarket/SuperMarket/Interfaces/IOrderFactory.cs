using SuperMarket.DTOs;
using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Interfaces
{
    interface  IOrderFactory
    {
        public Order CreateOrder(
            int customerId,
            IReadOnlyCollection<ShoppingCartItem> items,
            IReadOnlyCollection<OrderDiscountDto> discounts,
            decimal totalBeforeDiscounts,
            decimal totalPaid);

    }
}
