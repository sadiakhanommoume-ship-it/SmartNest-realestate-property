namespace SmartNest.Entities.Dtos;

// A plain description of an uploaded file, so the Facade does not depend on ASP.NET's IFormFile
public class ImageFileDto
{
    public string FileName { get; set; } = string.Empty;
    public long Length { get; set; }
    public Stream Content { get; set; } = Stream.Null;
}
