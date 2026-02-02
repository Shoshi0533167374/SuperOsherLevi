using SuperMarket.DTOs;
using SuperMarket.Interfaces;
using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Factories
{
    internal class OrderFactory : IOrderFactory
    {
        public Order CreateOrder(int customerId, 
            IReadOnlyCollection<ShoppingCartItem> items, 
            IReadOnlyCollection<OrderDiscountDto> discounts,
            decimal totalBeforeDiscounts,
            decimal totalPaid)     
        {
            return new Order(customerId, items, discounts, totalBeforeDiscounts, totalPaid);
        }
    }
}
