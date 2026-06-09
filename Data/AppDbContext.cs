using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using SportsClubManager.Models;

namespace SportsClubManager.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<SportEvent> Events => Set<SportEvent>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<Purchase> Purchases => Set<Purchase>();

    /// <summary>Calea fisierului SQLite (in folderul aplicatiei utilizatorului).</summary>
    public static string DbPath
    {
        get
        {
            var folder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dir = Path.Combine(folder, "SportsClubManager");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "club.db");
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Username).IsUnique();

        // decimal pe SQLite – pastram precizia preturilor
        b.Entity<SportEvent>().Property(e => e.TicketPrice).HasConversion<double>();
        b.Entity<SubscriptionPlan>().Property(p => p.Price).HasConversion<double>();
        b.Entity<Purchase>().Property(p => p.BasePrice).HasConversion<double>();
        b.Entity<Purchase>().Property(p => p.FinalPrice).HasConversion<double>();

        b.Entity<Purchase>()
            .HasOne(p => p.User)
            .WithMany(u => u.Purchases)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(b);
    }
}
