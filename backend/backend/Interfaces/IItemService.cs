using backend.Models;
using static backend.DTOs.ItemDtos;

namespace backend.Interfaces
{
    public interface IItemService
    {
        public Task<Item> CreateItemAsync(CreateItemRequest request);

        public Task<Item?> GetItemByIdAsync(int id);

        public Task<Item> UpdateItemAsync(int id, UpdateItemRequest request);

        public Task<Item> DeleteItemAsync(int id);
    }
}
