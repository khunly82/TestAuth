using System.ComponentModel.DataAnnotations;

namespace TestAuth.Dto
{
    public record LoginDto(
        [Required, EmailAddress]
        string Email,
        [Required]
        string Password
    );
}
