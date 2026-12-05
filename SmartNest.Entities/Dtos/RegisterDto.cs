using System.ComponentModel.DataAnnotations;

namespace SmartNest.Entities.Dtos;

public class RegisterDto
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, RegularExpression(@"^01[3-9]\d{8}$", ErrorMessage = "Enter a valid Bangladeshi phone number (01XXXXXXXXX).")]
    public string Phone { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    // Only "User" or "Agent". Nobody can register as Admin.
    [Required]
    public string Role { get; set; } = "User";
}
