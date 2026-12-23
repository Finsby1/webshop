using backend.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static backend.DTOs.CustomerDtos;
using backend.Models;

namespace backend.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: CustomersController/GetCustomerById/id
        [HttpGet("/customers/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCustomerById([FromRoute] int id)
        {
            Customer? customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }

        // POST: CustomersController/CreateCustomer
        [HttpPost("/customers")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerRequest request)
        {
            Customer newCustomer = await _customerService.CreateCustomerAsync(request);
            return CreatedAtAction(nameof(GetCustomerById), new { id = newCustomer.Id }, newCustomer);
        }

        // PUT: CustomersController/UpdateCustomer/id
        [HttpPut("/customers/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCustomer([FromRoute] int id, [FromBody] UpdateCustomerRequest request)
        {
            Customer? customer = await _customerService.UpdateCustomerAsync(id, request);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }

        // DELETE: CustomersController/DeleteCustomer/id
        [HttpDelete("/customers/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCustomer([FromRoute] int id)
        {
            Customer? customer = await _customerService.DeleteCustomerAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
