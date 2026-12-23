namespace backend.DTOs
{
    public class CustomerDtos
    {
        public record CreateCustomerRequest(
            string FirstName,
            string LastName,
            string Email,
            string? Phone,
            string? Address,
            string Password
        );

        public record GetCustomerRequest(int Id);

        public record CreateCustomerResponse(
            int Id,
            string FirstName,
            string LastName,
            string Email,
            string? Phone,
            string? Address
        );

        public record UpdateCustomerRequest(
            string FirstName,
            string LastName,
            string Email,
            string? Phone,
            string? Address,
            string Password
        );
    }
}
