using SuperMarket.Interfaces;
using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Services
{
    internal class NotificationService
    {
        private readonly List<Notification> _notifications = new();
        public IReadOnlyCollection<Notification> Notifications => _notifications;

        private readonly IWriter _sendWay;
        private readonly INotificationFactory _notificationFactory;

        private static NotificationService? _instance;
        private static readonly object _lockObj = new();

        private NotificationService(IWriter sendWay, INotificationFactory notificationFactory)
        {
            _sendWay = sendWay ?? throw new ArgumentNullException(nameof(sendWay));
            _notificationFactory = notificationFactory ?? throw new ArgumentNullException(nameof(notificationFactory));
        }

   
        public static NotificationService Init(IWriter sendWay, INotificationFactory notificationFactory)
        {
            lock (_lockObj)
            {
                if (_instance == null)
                {
                    _instance = new NotificationService(sendWay, notificationFactory);
                }
                return _instance;
            }
        }

   
        public static NotificationService Instance
        {
            get
            {
                if (_instance == null)
                    throw new InvalidOperationException("NotificationService not initialized yet.");
                return _instance;
            }
        }

    public void Subscribe(
            CheckoutService checkoutService,
            OrderService orderService,
            InventoryService inventoryService)
        {
            checkoutService.OrderCompleted += (sender, args) =>
            {
               var notification = _notificationFactory.CreateNoyification(
               target: $"Customer {args.CustomerId}",
               content: $"Your purchase was completed successfully. Total paid: {args.TotalPaid} $",
               products: args.Products?.ToList() ?? new List<Product>(),
               sendWay: _sendWay);
               notification.Send();
                _notifications.Add(notification);
            };
            orderService.ProductPurchasedFiveTimesInLastHour += (sender, args) =>
            {
                var notification = _notificationFactory.CreateNoyification(
                target: "Admin",
                content: $"The product {args.Product.Name} was purchased 5 times in the last hour",
                products: new List<Product>() { args.Product },
                sendWay: _sendWay);
                notification.Send();
                _notifications.Add(notification);
            };
            inventoryService.ProductOutOfStock += (sender, args) =>
            {
                var notification = _notificationFactory.CreateNoyification(
                target: "Admin",
                content: $"The product {args.Product.Name} out of stock",
                products: new List<Product>() { args.Product },
                sendWay: _sendWay);
                notification.Send();
                _notifications.Add(notification);
            };
        }
    }
}
