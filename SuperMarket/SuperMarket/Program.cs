using SuperMarket.DTOs;
using SuperMarket.Factories;
using SuperMarket.Implementations;
using SuperMarket.Interfaces;
using SuperMarket.Models;
using SuperMarket.Services;
using System;
using System.Linq;

namespace SuperMarket
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IOrderFactory orderFactory = new OrderFactory();
            INotificationFactory notificationFactory = new NotificationFactory();
            ICustomerFactory customerFactory = new CustomerFactory();
            IWriter writer = new ConsoleWriter();
            IReader reader = new ConsoleReader();

            OrderService.Init(orderFactory);
            NotificationService.Init(writer, notificationFactory);

            var inventoryService = InventoryService.Instance;
            var discountService = DiscountService.Instance;
            var orderService = OrderService.Instance;           
            var checkoutService = CheckoutService.Instance;
            var productService = ProductService.Instance;
            var cartService = ShoppingCartService.Instance;
            var notificationService = NotificationService.Instance;

           
            NotificationService.Instance.Subscribe(
                checkoutService,
                orderService,
                inventoryService);

            writer.Write("Welcome to Oshar Levi Supermarket!");

            var cart = new ShoppingCart(customerId: 1);
            var products = DefaultProductFactory.Instance.CreateDefaultProducts();

            bool running = true;
            while (running)
            {
                writer.NewLine();
                writer.Write("Available products:");
                var productsToDisplay = productService.GetAllProducts();
                int index = 0;
                foreach (var p in productsToDisplay)
                {
                    index++;
                    writer.Write($"{index}. {p.Name} - Available: {p.IsInStock}");
                }


                writer.NewLine();
                writer.Write("Enter product number to add to cart (0 to checkout, -1 to exit): ");
                int choice = reader.IntReader();

                if (choice == -1)
                {
                    running = false;
                    break;
                }
                else if (choice == 0)
                {
                    try
                    {
                        checkoutService.CompleteBuy(cart);
                        cart.Clear();
                    }
                    catch (Exception ex)
                    {
                        writer.Write($"Error: {ex.Message}");
                    }
                    break;
                }

                if (choice < 1 || choice > productsToDisplay.Count)
                {
                    writer.Write("Invalid choice.");
                    continue;
                }

                var selectedProduct = products.ElementAt(choice -1);

                writer.Write("Enter quantity: ");
                int quantity = reader.IntReader();

                try
                {
                    cartService.AddToCart(cart, selectedProduct, quantity);
                    writer.Write($"Added {quantity} of {selectedProduct.Name} to cart.");
                }
                catch (Exception ex)
                {
                    writer.Write($"Error: {ex.Message}");
                }

                writer.Write("Your cart: ");
                foreach (var p in cart.Items)
                {
                    writer.Write(p.ToString());
                }
            }

            writer.Write("Thank you for visiting Oshar Levi Supermarket!");
        }
    }
}
