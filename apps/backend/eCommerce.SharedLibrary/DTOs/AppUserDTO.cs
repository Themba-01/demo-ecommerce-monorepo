using System.ComponentModel.DataAnnotations;

namespace eCommerce.SharedLibrary.DTOs
{
    // public record AppUserDTO(
    //     int Id,
    //     string Name,
    //     string Email,
    //     string Address,
    //     string TelephoneNumber
    // );
    public record AppUserDTO
        (
            int Id,
            [Required] string Name,
            [Required] string TelephoneNumber,
            [Required] string Address,
            [Required, EmailAddress] string Email,
            [Required] string Password,
            [Required] string Role
        );
}