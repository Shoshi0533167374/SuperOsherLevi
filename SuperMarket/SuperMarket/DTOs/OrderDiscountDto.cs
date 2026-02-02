using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.DTOs
{
    internal class OrderDiscountDto
    {
        public int Id { get; init; }
        public decimal Amount { get; init; }

        public OrderDiscountDto(int id, decimal amount)
        {
            Id = id;
            Amount = amount;
        }
    }

}
