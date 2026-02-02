using SuperMarket.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Models
{
    internal class Order
    {
        public int CustomerId { get; init; }
        public IReadOnlyCollection<ShoppingCartItem> Items { get; init; }
        public IReadOnlyCollection<OrderDiscountDto> Discounts { get; init; }
        public decimal TotalBeforeDiscounts { get; init; }
        public decimal TotalPaid { get; init; }
        public DateTime OrderTime { get; init; }

        public Order(
            int customerId,
            IReadOnlyCollection<ShoppingCartItem> items,
            IReadOnlyCollection<OrderDiscountDto> discounts,
            decimal totalBeforeDiscounts,
            decimal totalPaid)
        {
            CustomerId = customerId;
            Items = items;
            Discounts = discounts;
            TotalBeforeDiscounts = totalBeforeDiscounts;
            TotalPaid = totalPaid;
            OrderTime = DateTime.Today;
        }
    }

}
