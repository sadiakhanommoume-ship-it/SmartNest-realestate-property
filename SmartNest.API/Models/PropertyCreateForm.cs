using SmartNest.Entities.Dtos;

namespace SmartNest.API.Models;

// Same fields as PropertyCreateDto + the image files (multipart/form-data)
public class PropertyCreateForm : PropertyCreateDto
{
    public List<IFormFile> Images { get; set; } = new();
}
