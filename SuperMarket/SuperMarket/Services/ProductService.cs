using SuperMarket.DTOs;
using SuperMarket.Factories;
using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SuperMarket.Services
{
    internal class ProductService
    {
        private readonly IReadOnlyCollection<Product> _products;
        private readonly InventoryService _inventoryService;

        private static readonly Lazy<ProductService> _instance = new(
            () => new ProductService(
                DefaultProductFactory.Instance.CreateDefaultProducts(),
                InventoryService.Instance));

        public static ProductService Instance => _instance.Value;

        private ProductService(
            IReadOnlyCollection<Product> products,
            InventoryService inventoryService)
        {
            _products = products;
            _inventoryService = inventoryService;
        }

        public IReadOnlyCollection<ProductAvailabilityDto> GetAllProducts()
        {
            return _products
                .Select(product =>
                    new ProductAvailabilityDto(
                        product.Name,
                        _inventoryService.CanReserve(product.SKU, 1)))
                .ToList();
        }
    }
}
