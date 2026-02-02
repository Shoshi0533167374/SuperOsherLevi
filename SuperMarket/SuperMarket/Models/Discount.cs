using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Models
{
    internal abstract class Discount
    {
        public int Id { get; }
        public DateTime Expiration { get; }

        public Discount(int id, DateTime expiration)
        {
            Id = id;
            Expiration = expiration;
        }

        public bool IsValid() => DateTime.Now <= Expiration;

        public abstract decimal CalculateDiscount(ShoppingCart shoppingCart);
    }
}

