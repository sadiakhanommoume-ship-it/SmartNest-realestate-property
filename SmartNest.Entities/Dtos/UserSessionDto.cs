namespace SmartNest.Entities.Dtos;

// What the website remembers about a logged-in person (stored in the login cookie)
public class UserSessionDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
