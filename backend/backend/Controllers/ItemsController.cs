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
        public async Task<IActionResult> GetItemById([FromRoute] int id)
        {
            Item? newItem = await _itemService.GetItemByIdAsync(id);
            if (newItem == null)
            {
                return NotFound();
            }
            return Ok(newItem);
        }

        // DELETE: ItemsController/DeleteItem/id
        [HttpDelete("/items/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteItem([FromRoute] int id)
        {
            Item deletedItem = await _itemService.DeleteItemAsync(id);

            if (deletedItem == null)
            {
                return NotFound();
            }

            return Ok(deletedItem);
        }
    }
}
