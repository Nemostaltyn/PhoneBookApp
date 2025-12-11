using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using PhoneBookApp.Model;

namespace PhoneBookApp;

public class PhoneBookContext : DbContext {
    public DbSet<Contact> Contacts { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost:5432;Database=PhoneBookDb;Username=postgresql;Password=DB_PASSWORD")
                      .LogTo(Console.WriteLine, LogLevel.Information)
                      .EnableSensitiveDataLogging();
    }
}
