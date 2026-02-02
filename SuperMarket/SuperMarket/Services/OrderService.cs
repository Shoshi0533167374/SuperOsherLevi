using SuperMarket.DTOs;
using SuperMarket.Interfaces;
using SuperMarket.Models;

internal class OrderService
{
    private readonly List<Order> _orders = new();
    public IReadOnlyCollection<Order> Orders => _orders;
    private readonly IOrderFactory _orderFactory;
    public event EventHandler<ProductPurchasedFiveTimesInLastHourEventArgs>? ProductPurchasedFiveTimesInLastHour;

    private static OrderService? _instance;
    private static readonly object _lock = new();

    public static OrderService Instance
    {
        get
        {
            if (_instance == null) throw new InvalidOperationException("OrderService not initialized. Call Init() first.");
            return _instance;
        }
    }

    private OrderService(IOrderFactory orderFactory)
    {
        _orderFactory = orderFactory ?? throw new ArgumentNullException(nameof(orderFactory));
    }

    // Initialize once
    public static void Init(IOrderFactory orderFactory)
    {
        lock (_lock)
        {
            if (_instance != null) throw new InvalidOperationException("OrderService already initialized");
            _instance = new OrderService(orderFactory);
        }
    }

    public void RaiseProductPurchaseThresholdEventIfNeeded(Order order)
    {
        var ordersInLastHour = _orders.Where(o => o.OrderTime >= order.OrderTime.AddHours(-1));
        foreach (var item in order.Items)
        {
            if (ordersInLastHour.Count(o => o.Items.Any(i => i.Product.SKU == item.Product.SKU)) == 5)
            {
                ProductPurchasedFiveTimesInLastHourEventArgs args = new(item.Product);
                ProductPurchasedFiveTimesInLastHour?.Invoke(this, args);
            }
        }
    }

    public Order AddOrder(
        int customerId,
        IReadOnlyCollection<ShoppingCartItem> items,
        IReadOnlyCollection<OrderDiscountDto> orderDiscounts,
        decimal totalBeforeDiscount,
        decimal totalPaid)
    {
        Order order = _orderFactory.CreateOrder(
            customerId,
            items,
            orderDiscounts,
            totalBeforeDiscount,
            totalPaid);
        _orders.Add(order);
        RaiseProductPurchaseThresholdEventIfNeeded(order);
        return order;
    }
}
