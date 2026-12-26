using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using static backend.DTOs.ItemDtos;
using backend.Interfaces;

namespace backend.Services
{
    public class ItemService : IItemService
    {
        private readonly AppDbContext _context;

        public ItemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Item> CreateItemAsync(CreateItemRequest request)
        {
            Item newItem = new()
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.Stock ?? 0
            };
            _context.Items.Add(newItem);
            await _context.SaveChangesAsync();
            return newItem;
        }

        public async Task<Item?> GetItemByIdAsync(int id)
        {
            Item? item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                throw new ArgumentException("Item not found");
            }
            return item;
        }

        public async Task<Item> DeleteItemAsync(int id)
        {
            Item? item = await GetItemByIdAsync(id);
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return item;
        }
    }
}
