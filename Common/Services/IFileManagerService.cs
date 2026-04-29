using Microsoft.AspNetCore.Http;

namespace Common.Services;

public interface IFileManagerService
{
    string? ToBase64(IFormFile? file);
    string? SaveFile(IFormFile? file, string? path = null, string? name = null);
    void DeleteFile(string? path);
}
