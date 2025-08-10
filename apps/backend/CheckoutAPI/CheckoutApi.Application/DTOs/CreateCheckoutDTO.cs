using eCommerce.SharedLibrary.DTOs;


namespace CheckoutApi.Application.DTOs
{
    

    public record CreateCheckoutDTO(
        string Email,
        AddressDTO ShippingAddress,
        PaymentDetailsDTO PaymentDetails
    );

    
}