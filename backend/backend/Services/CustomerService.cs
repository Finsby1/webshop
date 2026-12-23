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
            Customer? customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                throw new ArgumentException("Customer not found");
            }
            return customer;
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

        public async Task<Customer?> UpdateCustomerAsync(int id, UpdateCustomerRequest request)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                throw new ArgumentException("Customer not found");
            }
            customer.FirstName = request.FirstName;
            customer.LastName = request.LastName;
            customer.Email = request.Email;
            customer.Phone = request.Phone;
            customer.Address = request.Address;
            if (!string.IsNullOrEmpty(request.Password))
            {
                customer.PasswordHash = _passwordHasher.HashPassword(customer, request.Password);
            }
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                throw new ArgumentException("Customer not found");
            }
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return customer;
        }
    }
}
