using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SMS.Data.Entities;

namespace SMS.Web.Models;

public class RegisterViewModel
{        
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    [Remote(action: "VerifyEmailAddress", controller: "User",  ErrorMessage = "Email address is already in use")]
    public string Email { get; set; } = string.Empty;
   
    public string Password { get; set; } = string.Empty;

    [Compare("Password", ErrorMessage = "Confirm password doesn't match, Try again !")]
    [Display(Name = "Confirm Password")]  
    public string PasswordConfirm  { get; set; } = string.Empty;

    public Role Role { get; set; } = Role.guest;
}

