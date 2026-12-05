namespace SmartNest.Facade.Interfaces;

// The Facade only says "save this file". WHERE it is saved (disk, cloud) is decided by the API project.
public interface IFileStorage
{
    // returns a relative url such as /uploads/3f2a....jpg
    Task<string> SaveAsync(Stream content, string extension);

    // removes a file that was saved before (url as returned by SaveAsync)
    Task DeleteAsync(string url);
}
