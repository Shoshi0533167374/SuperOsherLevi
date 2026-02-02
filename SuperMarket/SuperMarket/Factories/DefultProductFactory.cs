using SuperMarket.Models;
using System;
using System.Collections.Generic;

namespace SuperMarket.Factories
{
    internal class DefaultProductFactory
    {
        private static readonly Lazy<DefaultProductFactory> _instance = new(
            () => new DefaultProductFactory());

        public static DefaultProductFactory Instance => _instance.Value;

        private DefaultProductFactory() { }

        public IReadOnlyCollection<Product> CreateDefaultProducts()
        {
            var producter1 = new Producer(1, "Tnuva");
            var producter2 = new Producer(2, "Strauss");

            return new List<Product>
            {
                new Product(
                    sku: 1001,
                    name: "Milk",
                    price: 6.5m,
                    producerId: producter1.Id),

                new Product(
                    sku: 1002,
                    name: "Cheese",
                    price: 12m,
                     producerId: producter1.Id),

                new Product(
                    sku: 2001,
                    name: "Chocolate",
                    price: 8m,
                    producerId: producter2.Id)
            };
        }
    }
}
