using System.ComponentModel.DataAnnotations;

namespace JiraClone.Application.DTOs
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        // In a real app, you might not let users pick "Admin" via an open API, 
        // but for this project, it's helpful to test both roles.
        public string Role { get; set; } = "User";
    }
}
