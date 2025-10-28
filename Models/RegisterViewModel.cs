using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password is required")]
    [MinLength(6)]
    public string Password { get; set; }
}