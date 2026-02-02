using SuperMarket.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Factories
{
    internal class DefaultDiscountFactory
    {
        private static readonly Lazy<DefaultDiscountFactory> _instance = new(
            () => new DefaultDiscountFactory());    
        public static readonly DefaultDiscountFactory Instance = _instance.Value;

        private DefaultDiscountFactory() { }

        public ConcurrentBag<Discount> CreateDefaultDiscountList()
        {
            ConcurrentBag<Discount> discounts = new()
            {
                new GlobalDiscount (1, DateTime.Now.AddDays(10), 5),
                new ProductDiscount (1, DateTime.Now.AddDays(2),1001 ,1),
            };
            return discounts;

        }

    }
}
