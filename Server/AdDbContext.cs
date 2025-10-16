using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source = STHQ0128-06; Initial Catalog = Elmin; User ID = Admin; Password = admin; Connect Timeout = 30; Encrypt = True; Trust Server Certificate = True");
    }
}