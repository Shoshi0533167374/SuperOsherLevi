using SuperMarket.DTOs;
using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SuperMarket.Services
{
    internal class CheckoutService
    {
        private readonly DiscountService _discountService;
        private readonly OrderService _orderService;
        private readonly InventoryService _inventoryService;

        public event EventHandler<OrderCompletedEventArgs>? OrderCompleted;

        private static readonly Lazy<CheckoutService> _instance = new(() =>
            new CheckoutService(
                DiscountService.Instance,
                OrderService.Instance,
                InventoryService.Instance));

        public static CheckoutService Instance => _instance.Value;

      
        private CheckoutService(
            DiscountService discountService,
            OrderService orderService,
            InventoryService inventoryService)
        {
            _discountService = discountService;
            _orderService = orderService;
            _inventoryService = inventoryService;
        }

        private decimal CalculateSubtotal(ShoppingCart cart)
        {
            return cart.Items.Sum(item => item.Product.Price * item.Quantity);
        }

        private decimal CalculateTotalDiscount(ShoppingCart cart)
        {
            return _discountService.GetTotalDiscount(cart);
        }

        public decimal CalculateFinalTotal(ShoppingCart cart)
        {
            var subtotal = CalculateSubtotal(cart);
            var discount = CalculateTotalDiscount(cart);
            return Math.Max(0, subtotal - discount);
        }

        private void UpdateInventory(ShoppingCart cart)
        {
            foreach (var item in cart.Items)
            {
                _inventoryService.Sell(item.Product.SKU, item.Quantity);
            }
        }

        public void CompleteBuy(ShoppingCart cart)
        {
            var subtotal = CalculateSubtotal(cart);
            var totalDiscount = CalculateTotalDiscount(cart);
            var finalTotal = CalculateFinalTotal(cart);

            var orderDiscounts = _discountService.GetValidDiscounts()
                .Select(d => new OrderDiscountDto(d.Id, d.CalculateDiscount(cart)))
                .ToList();

            var orderProducts = cart.Items.Select(item => item.Product).ToList();

            UpdateInventory(cart);

            _orderService.AddOrder(
                cart.CustomerId,
                cart.Items,
                orderDiscounts,
                subtotal,
                finalTotal
            );
            OrderCompletedEventArgs args =
                new(cart.CustomerId, orderProducts, finalTotal);
            OrderCompleted?.Invoke(this, args);
        }
    }
}