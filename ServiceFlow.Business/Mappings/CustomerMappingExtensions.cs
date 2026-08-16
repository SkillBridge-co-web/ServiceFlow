
using ServiceFlow.Business.DTOs;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Mappings
{
    public static class CustomerMappingExtensions
    {
        public static CustomerDto ToDto(this Customer customer)
        {
            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                Notes = customer.Notes
            };
        }
    }
}