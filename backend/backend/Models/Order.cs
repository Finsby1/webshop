namespace backend.Models
{
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }

    public class Order
    {
        public int Id { get; set; }
        public required DateTime OrderDate { get; set; }
        public required decimal TotalAmount { get; set; } = 0;
        public required string Status { get; set; } = OrderStatus.Pending.ToString();

        public required List<OrderItem> OrderItems { get; set; } = new();
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
    }
}
