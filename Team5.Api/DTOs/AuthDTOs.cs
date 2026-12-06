using System.ComponentModel.DataAnnotations;

namespace Team5.Api.DTOs
{
    // Body of POST /api/auth/login.
    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}