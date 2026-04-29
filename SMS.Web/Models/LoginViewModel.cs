using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SMS.Data.Entities;

namespace SMS.Web.Models;

public class LoginViewModel
{        
   
    [EmailAddress]
    public string Email { get; set; } = string.Empty;   
    public string Password { get; set; } = string.Empty;

}

