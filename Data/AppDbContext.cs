using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Models;

namespace ExpenseTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Expense> Expenses { get; set; }
   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Food" },
            new Category { Id = 2, Name = "Transportation" },
            new Category { Id = 3, Name = "Housing" },
            new Category { Id = 4, Name = "Utilities & Bills" },
            new Category { Id = 5, Name = "Healthcare" },
            new Category { Id = 6, Name = "Entertainment" },
            new Category { Id = 7, Name = "Shopping" },
            new Category { Id = 8, Name = "Education" },
            new Category { Id = 9, Name = "Investments" },
            new Category { Id = 10, Name = "Miscellaneous" }
        );
    }
}
