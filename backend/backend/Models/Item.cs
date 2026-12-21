namespace backend.Models
{
    public class Item
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; } = 0;

        public List<OrderItem> OrderItems { get; set; } = new();
    }
}
