namespace backend.Models
{
    public class Item
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; } = 0;

        public List<Order> Orders { get; set; } = new();
    }
}
