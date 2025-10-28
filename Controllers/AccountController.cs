using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http;

namespace ExpenseTracker.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _context;

    public AccountController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Auth(string form = "login")
    {
        ViewBag.ActiveForm = form;
        ViewBag.LoginError = TempData["LoginError"];
        ViewBag.RegisterError = TempData["RegisterError"];
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            TempData["LoginError"] = "Email and password are required";
            return RedirectToAction("Auth", new { form = "login" });
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || !VerifyPassword(password, user.PasswordHash))
        {
            TempData["LoginError"] = "Invalid email or password";
            return RedirectToAction("Auth", new { form = "login" });
        }

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.Name);

        return RedirectToAction("Index", "Expenses");
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (string.IsNullOrEmpty(model.Name))
        {
            TempData["RegisterError"] = "Name is required";
            return RedirectToAction("Auth", new { form = "register" });
        }

        if (string.IsNullOrEmpty(model.Email))
        {
            TempData["RegisterError"] = "Email is required";
            return RedirectToAction("Auth", new { form = "register" });
        }

        if (string.IsNullOrEmpty(model.Password) || model.Password.Length < 6)
        {
            TempData["RegisterError"] = "Password must be at least 6 characters";
            return RedirectToAction("Auth", new { form = "register" });
        }

        if (await _context.Users.AnyAsync(u => u.Email == model.Email))
        {
            TempData["RegisterError"] = "Email is already taken";
            return RedirectToAction("Auth", new { form = "register" });
        }

        var user = new User
        {
            Name = model.Name,
            Email = model.Email,
            PasswordHash = HashPassword(model.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Expenses");
    }
    
    private string HashPassword(string password)
    {
        byte[] salt = new byte[128 / 8];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: password!,
            salt: salt,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 10000,
            numBytesRequested: 256 / 8));

        return $"{Convert.ToBase64String(salt)}.{hashed}";
    }

    private bool VerifyPassword(string password, string storedHash)
    {
        var parts = storedHash.Split('.');
        if (parts.Length != 2) return false;

        var salt = Convert.FromBase64String(parts[0]);
        var hash = parts[1];

        string hashedInput = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: password!,
            salt: salt,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 10000,
            numBytesRequested: 256 / 8));

        return hashedInput == hash;
    }
}
