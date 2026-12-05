using SmartNest.Facade.Interfaces;

namespace SmartNest.API.Services;

// Saves uploaded images into SmartNest.API/wwwroot/uploads
public class LocalFileStorage : IFileStorage
{
    private readonly string _folder;

    public LocalFileStorage(IWebHostEnvironment env)
    {
        var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        _folder = Path.Combine(webRoot, "uploads");
        Directory.CreateDirectory(_folder);
    }

    public async Task<string> SaveAsync(Stream content, string extension)
    {
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(_folder, fileName);
        await using var fs = new FileStream(fullPath, FileMode.Create);
        await content.CopyToAsync(fs);
        return $"/uploads/{fileName}";
    }

    public Task DeleteAsync(string url)
    {
        // use only the file name, so nobody can delete files outside the uploads folder
        var fullPath = Path.Combine(_folder, Path.GetFileName(url));
        if (File.Exists(fullPath)) File.Delete(fullPath);
        return Task.CompletedTask;
    }
}
