using System.ComponentModel.DataAnnotations;

namespace StudentNameMVC.Models;

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? Error { get; set; }
}

