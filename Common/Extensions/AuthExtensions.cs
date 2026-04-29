using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Extensions;

public static class AuthExtensions
{
   
    // -------------------------- VIEW Authorisation Helper -------------------------//
    // ClaimsPrincipal - HasOneOfRoles extension method to check if a user has any of the roles in a comma separated string
    public static bool HasOneOfRoles(this ClaimsPrincipal claims, string rolesString)
    {
        // split string into an array of roles
        var roles = rolesString.Split(",");

        // linq query to check that ClaimsPrincipal has one of these roles
        return roles.FirstOrDefault(role => claims.IsInRole(role)) != null;
    }

    // --------------------------- AUTHENTICATION Helper ----------------------------//
    // IServiceCollection extension method adding cookie authentication 
    public static void AddCookieAuthentication(this IServiceCollection services, 
                                                string notAuthorised = "/User/ErrorNotAuthorised", 
                                                string notAuthenticated= "/User/ErrorNotAuthenticated")
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options => {
                    options.AccessDeniedPath = notAuthorised;
                    options.LoginPath = notAuthenticated;
                });
    }

    // --------------------------- AUTHENTICATION Helpers ----------------------------//
    // ClaimsPrincipal extension method to extract user id (sid) from claims
    public static int GetSignedInUserId(this ClaimsPrincipal user)
    {
        return int.TryParse(user.GetClaimValue(ClaimTypes.Sid), out int userId) ? userId : 0;

    }

    // ClaimsPrincipal extension method to retrieve the primary role (required for authenticated users)
    public static string GetSignedInUserRole(this ClaimsPrincipal user)
    {
        return user.GetClaimValue(ClaimTypes.Role) ?? "unknown";
    }

    // ClaimsPrincipal extension method to check if user is authenticated
    public static bool IsAuthenticated(this ClaimsPrincipal user)
    {
        return user != null && user.Identity != null && user.Identity.IsAuthenticated;
    }
   
    // ClaimsPrincipal extension method to get a claim value by type.
    public static string? GetClaimValue(this ClaimsPrincipal user, string claimType)
    {
        if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
        {
            throw new InvalidOperationException("User must be authenticated to retrieve role.");
        }
       
        var claim = user.Claims.FirstOrDefault(c => string.Equals(c.Type, claimType, StringComparison.OrdinalIgnoreCase));
        if (string.IsNullOrWhiteSpace(claim?.Value))
        {
            throw new InvalidOperationException("Authenticated user does not have a role claim.");
        }

        return claim.Value;
    }
}

