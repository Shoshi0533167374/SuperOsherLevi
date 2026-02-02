using SuperMarket.Factories;
using SuperMarket.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace SuperMarket.Services
{
    internal class DiscountService
    {
        private readonly ConcurrentBag<Discount> _discountList;

        private static readonly Lazy<DiscountService> _instance = new(
            () => new DiscountService(
                DefaultDiscountFactory.Instance.CreateDefaultDiscountList()));

        public static readonly DiscountService Instance = _instance.Value;

        private DiscountService(ConcurrentBag<Discount> discountList)
        {
            _discountList = discountList;
        }

        public IReadOnlyList<Discount> GetValidDiscounts()
        {
            return _discountList
                .Where(d => d.IsValid())
                .ToList();
        }

        public decimal GetTotalDiscount(ShoppingCart cart)
        {
            var validDiscounts = GetValidDiscounts();

            return validDiscounts.Sum(d => d.CalculateDiscount(cart));
        }
    }
}
