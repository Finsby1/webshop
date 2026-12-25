using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static backend.DTOs.ItemDtos;

namespace backend.Controllers
{
    public class ItemsController : Controller
    {

        private readonly IItemService _itemService;

        public ItemsController(IItemService itemService)
        {
            _itemService = itemService;
        }


        // GET: ItemsController/Create
        [HttpPost("/items")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateItem([FromBody] CreateItemRequest request)
        {
            Item newItem = await _itemService.CreateItemAsync(request);

            return CreatedAtAction(nameof(GetItemById), new { id = newItem.Id }, newItem);
        }

        // GET: ItemsController/GetItemById/id
        [HttpGet("/items/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetItemById(int id)
        {
            Item? item = await _itemService.GetItemByIdAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }
    }
}
