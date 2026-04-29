
using Microsoft.AspNetCore.Http;

namespace Common.Extensions;

public static class FormFileExtensions
{
    // extension method to convert an IFormFile to a base64 string for storage in the database
    public static string? ToBase64(this IFormFile file)
    {
        // check a file was uploaded
        if (file is null || file.Length == 0)
        {
            return null;
        }

        string base64Encoding = string.Empty;
        using (var memoryStream = new MemoryStream())
        {
            file.CopyTo(memoryStream);
            base64Encoding = Convert.ToBase64String(memoryStream.ToArray());
        }
        return $"data:{file.ContentType};base64,{base64Encoding}";
    }

    public static string? ToSavedFile(this IFormFile file, string? path = null, string? name = null)
    {
        // check a file was uploaded
        if (string.IsNullOrEmpty(file?.FileName))
        { 
            return null;
        }

        // use new name with existing extension or uploaded file name
        name = (name is null) ? file.FileName : $"{name}{Path.GetExtension(file.FileName)}";

        // check if path exists, if not create it
        bool exists = Directory.Exists(Path.Combine("wwwroot", path ?? string.Empty));
        if (!exists)
        {  
            Directory.CreateDirectory(Path.Combine("wwwroot", path ?? string.Empty));
        }
        // create a filePath
        var filePath = Path.Combine(path ?? string.Empty, Path.GetFileName(name));

        // copy file to wwwroot using filePath
        using (var stream = File.Create(Path.Combine("wwwroot", filePath)))
        {
            file.CopyTo(stream);
        }

        return "/" + filePath; // return file path url
    }

    public static void DeleteFile(this string? path)
    {
        // check path is not null/empty, a url, or a base64 string before trying to delete
        if (string.IsNullOrWhiteSpace(path) ||
            path.StartsWith("http", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var filePath = Path.Combine("wwwroot", path.TrimStart('/'));
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

}
