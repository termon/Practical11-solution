using Microsoft.AspNetCore.Http;
using Common.Extensions;
using Microsoft.AspNetCore.StaticAssets;

namespace Common.Services;

public class FileManager
{
    public static string? ToBase64(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            return null;
        }

        return file.ToBase64();
    }


    public static string? SaveFile(IFormFile? file, string? path = null, string? name = null)
    {
        if (file == null || file.Length == 0)
        {
            return null;
        }

        return file.ToSavedFile(path, name);
    }

    public static void DeleteFile(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        path.DeleteFile();
    }
}
