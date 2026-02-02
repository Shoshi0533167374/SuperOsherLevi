using SuperMarket.Models;

internal class OrderCompletedEventArgs : EventArgs
{
    public int CustomerId { get; }
    public IReadOnlyCollection<Product> Products { get; }
    public decimal TotalPaid { get; }

    public OrderCompletedEventArgs(
        int customerId,
        IReadOnlyCollection<Product>? products,
        decimal totalPaid)
    {
        CustomerId = customerId;
        Products = products ?? Array.Empty<Product>();
        TotalPaid = totalPaid;
    }
}
