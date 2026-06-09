using System;
using System.Linq;
using SportsClubManager.Models;
using SportsClubManager.Services;

namespace SportsClubManager.Data;

/// <summary>
/// Creeaza baza de date la prima rulare si insereaza conturi + date demo.
/// Conturi de test:
///   admin / admin123        (Admin)
///   membru / membru123      (Member)
///   abonat / abonat123      (Subscriber)
/// </summary>
public static class DbSeeder
{
    public static void EnsureSeeded()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User
                {
                    Username = "admin",
                    FullName = "Administrator Club",
                    Role = Role.Admin,
                    PasswordHash = PasswordHasher.Hash("admin123")
                },
                new User
                {
                    Username = "membru",
                    FullName = "Membru Demonstrativ",
                    Role = Role.Member,
                    PasswordHash = PasswordHasher.Hash("membru123")
                },
                new User
                {
                    Username = "abonat",
                    FullName = "Abonat Demonstrativ",
                    Role = Role.Subscriber,
                    PasswordHash = PasswordHasher.Hash("abonat123"),
                    Points = 60
                });
        }

        if (!db.SubscriptionPlans.Any())
        {
            db.SubscriptionPlans.AddRange(
                new SubscriptionPlan { Name = "Lunar", DurationDays = 30, Price = 99m, Description = "Acces nelimitat 30 de zile." },
                new SubscriptionPlan { Name = "Trimestrial", DurationDays = 90, Price = 249m, Description = "Acces nelimitat 3 luni." },
                new SubscriptionPlan { Name = "Anual", DurationDays = 365, Price = 799m, Description = "Acces nelimitat un an." });
        }

        if (!db.Events.Any())
        {
            db.Events.AddRange(
                new SportEvent { Name = "Derby Local", Sport = "Fotbal", Location = "Stadion Central", Date = DateTime.Now.AddDays(7), TicketPrice = 50m, Capacity = 500, TicketsSold = 120 },
                new SportEvent { Name = "Cupa de Baschet", Sport = "Baschet", Location = "Sala Polivalenta", Date = DateTime.Now.AddDays(14), TicketPrice = 35m, Capacity = 200, TicketsSold = 40 },
                new SportEvent { Name = "Turneu Tenis", Sport = "Tenis", Location = "Arena Tenis", Date = DateTime.Now.AddDays(21), TicketPrice = 70m, Capacity = 80, TicketsSold = 10 },
                new SportEvent { Name = "Meci Amical (trecut)", Sport = "Fotbal", Location = "Stadion Central", Date = DateTime.Now.AddDays(-5), TicketPrice = 40m, Capacity = 300, TicketsSold = 250 });
        }

        db.SaveChanges();
    }
}
