using ExpenseTrackerApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Expense>()
            .Property(e => e.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

        //modelBuilder.Entity<Category>()
        //    .HasData(
        //        new Category
        //        {
        //            Id = 1,
        //            Name = "Food"
        //        },
        //        new Category
        //        {
        //            Id = 2,
        //            Name = "Transport"
        //        },
        //        new Category
        //        {
        //            Id = 3,
        //            Name = "Media"
        //        }
        //    );

    }
}