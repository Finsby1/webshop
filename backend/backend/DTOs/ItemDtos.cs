namespace backend.DTOs
{
    public class ItemDtos
    {
        public record CreateItemRequest(string Name, 
            string Description, 
            decimal Price, 
            int? Stock
        );

        public record UpdateItemRequest(string Name,
            string Description,
            decimal Price,
            int? Stock
        );
    }
}
