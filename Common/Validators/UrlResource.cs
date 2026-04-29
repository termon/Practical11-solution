// Custom Validator - can be used via [UrlResource] on model attribute
using System.ComponentModel.DataAnnotations;

namespace Common.Validators;

public class UrlResource : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
    {
        var url = value as string;   // extract url from validation value

        // check a url was provided and is points to a valid resource
        if (url != null && !UrlResourceExists(url))
        {
            return new ValidationResult($"The {ctx.DisplayName} field URL resource does not exist");
        }
        return ValidationResult.Success;
    }

    // verify url points to a valid resource   
    private bool UrlResourceExists(string url)
    {
        using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) })
        {
            try
            {
                var response = http.SendAsync(new HttpRequestMessage(HttpMethod.Head, url)).Result;
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed)
                {
                    response = http.GetAsync(url).Result;
                    return response.IsSuccessStatusCode;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }           
        }
    }

}
