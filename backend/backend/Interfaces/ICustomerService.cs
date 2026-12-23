using backend.Models;
using static backend.DTOs.CustomerDtos;

namespace backend.Interfaces
{
    public interface ICustomerService
    {
        public Task<Customer> CreateCustomerAsync(CreateCustomerRequest request);

        public Task<Customer?> GetCustomerByIdAsync(int id);

        public Task<Customer?> UpdateCustomerAsync(int id, UpdateCustomerRequest request);

        public Task<Customer> DeleteCustomerAsync(int id);
    }
}
