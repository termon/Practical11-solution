using Microsoft.AspNetCore.Http;

namespace Common.Services;

public class FileManagerService : IFileManagerService
{
    public string? ToBase64(IFormFile? file)
    {
        return FileManager.ToBase64(file);
    }

    public string? SaveFile(IFormFile? file, string? path = null, string? name = null)
    {
        return FileManager.SaveFile(file, path, name);
    }

    public void DeleteFile(string? path)
    {
        FileManager.DeleteFile(path);
    }
}
