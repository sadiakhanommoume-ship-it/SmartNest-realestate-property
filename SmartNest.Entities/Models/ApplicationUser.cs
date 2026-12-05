using Microsoft.AspNetCore.Identity;

namespace SmartNest.Entities.Models;

// Table: AspNetUsers (Admin, Agent and User all live here; role decides who they are)
// Phone number uses the built-in IdentityUser.PhoneNumber column.
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Property> Properties { get; set; } = new List<Property>();     // as Agent
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();      // as User
    public ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();        // as User
    public ICollection<ViewHistory> ViewHistories { get; set; } = new List<ViewHistory>();
}
