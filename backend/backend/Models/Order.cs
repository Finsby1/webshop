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
        public required DateTime OrderDate { get; set; }
        public required decimal TotalAmount { get; set; } = 0;
        public required string Status { get; set; } = OrderStatus.Pending.ToString();

        public required List<Item> Items { get; set; } = new();
        public Customer Customer { get; set; } = null!;
    }
}
