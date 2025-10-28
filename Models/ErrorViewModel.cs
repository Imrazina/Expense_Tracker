using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}

public class User
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Email { get; set; }
    
    public required string PasswordHash { get; set; }
}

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

public class Category
{
    public int Id { get; set; } 
    public string Name { get; set; } = string.Empty;

    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}

public class Expense
{
    public int Id { get; set; } 
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "User is required")]
    public int UserId { get; set; }

    public User? User { get; set; } 

    [Required(ErrorMessage = "Category is required")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }  
}
