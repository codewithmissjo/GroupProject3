using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace GroupProject.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        //Database.Migrate();
    }
    
    public DbSet<Scooter> Scooters { get; set; }

    public DbSet<Rental> Rentals { get; set; }
}