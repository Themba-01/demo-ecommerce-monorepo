using eCommerce.SharedLibrary.DTOs;
namespace eCommerce.SharedLibrary.DTOs
{
    public record AddressDTO(
        string Street,
        string City,
        string State,
        string PostalCode,
        string Country
    );
}