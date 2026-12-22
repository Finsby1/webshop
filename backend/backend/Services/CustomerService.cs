using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using static backend.DTOs.CustomerDtos;
using backend.Interfaces;

namespace backend.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Customer> _passwordHasher;

        public CustomerService(AppDbContext context, IPasswordHasher<Customer> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }
        
        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<Customer> CreateCustomerAsync(CreateCustomerRequest request)
        {
            Customer newCustomer = new()
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                Address = request.Address

            };
            newCustomer.PasswordHash = _passwordHasher.HashPassword(newCustomer, request.Password);
            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();
            return newCustomer;
        }
    }
}
