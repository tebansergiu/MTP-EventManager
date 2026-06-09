using System;
using System.Collections.Generic;
using System.Linq;
using SportsClubManager.Data;
using SportsClubManager.Models;

namespace SportsClubManager.Services;

public record PurchaseResult(bool Success, string Message, Purchase? Purchase = null);

public class PurchaseService
{
    /// <summary>Cumpara un bilet la un eveniment. Aplica reducerea de loialitate si acorda puncte.</summary>
    public PurchaseResult BuyTicket(int userId, int eventId)
    {
        using var db = new AppDbContext();
        var user = db.Users.Find(userId);
        var ev = db.Events.Find(eventId);

        if (user is null) return new(false, "Utilizator inexistent.");
        if (ev is null) return new(false, "Eveniment inexistent.");
        if (!ev.IsUpcoming) return new(false, "Evenimentul a trecut deja.");
        if (ev.TicketsAvailable <= 0) return new(false, "Bilete epuizate.");

        var discount = AchievementService.GetDiscountPercent(user.Points);
        var basePrice = ev.TicketPrice;
        var finalPrice = Math.Round(basePrice * (100 - discount) / 100m, 2);
        var points = AchievementService.PointsPerTicket;

        var purchase = new Purchase
        {
            UserId = user.Id,
            Type = PurchaseType.Ticket,
            EventId = ev.Id,
            BasePrice = basePrice,
            DiscountPercent = discount,
            FinalPrice = finalPrice,
            PointsEarned = points
        };

        ev.TicketsSold += 1;
        user.Points += points;

        db.Purchases.Add(purchase);
        db.SaveChanges();

        return new(true,
            $"Bilet cumparat: {finalPrice} lei (reducere {discount}%). +{points} puncte.",
            purchase);
    }

    /// <summary>Cumpara un abonament. Aplica reducerea de loialitate si acorda puncte.</summary>
    public PurchaseResult BuySubscription(int userId, int planId)
    {
        using var db = new AppDbContext();
        var user = db.Users.Find(userId);
        var plan = db.SubscriptionPlans.Find(planId);

        if (user is null) return new(false, "Utilizator inexistent.");
        if (plan is null) return new(false, "Abonament inexistent.");

        var discount = AchievementService.GetDiscountPercent(user.Points);
        var basePrice = plan.Price;
        var finalPrice = Math.Round(basePrice * (100 - discount) / 100m, 2);
        var points = AchievementService.PointsPerSubscription;

        var purchase = new Purchase
        {
            UserId = user.Id,
            Type = PurchaseType.Subscription,
            SubscriptionPlanId = plan.Id,
            BasePrice = basePrice,
            DiscountPercent = discount,
            FinalPrice = finalPrice,
            PointsEarned = points,
            ValidUntil = DateTime.UtcNow.AddDays(plan.DurationDays)
        };

        user.Points += points;

        db.Purchases.Add(purchase);
        db.SaveChanges();

        return new(true,
            $"Abonament '{plan.Name}' cumparat: {finalPrice} lei (reducere {discount}%). +{points} puncte.",
            purchase);
    }

    /// <summary>Marcheaza prezenta la un bilet -> bonus de puncte (folosit de admin).</summary>
    public PurchaseResult MarkAttendance(int purchaseId)
    {
        using var db = new AppDbContext();
        var p = db.Purchases.Find(purchaseId);
        if (p is null) return new(false, "Cumparare inexistenta.");
        if (p.Type != PurchaseType.Ticket) return new(false, "Doar biletele au prezenta.");
        if (p.Attended) return new(false, "Prezenta deja inregistrata.");

        var user = db.Users.Find(p.UserId);
        p.Attended = true;
        if (user is not null) user.Points += AchievementService.PointsPerAttendance;

        db.SaveChanges();
        return new(true, $"Prezenta inregistrata. +{AchievementService.PointsPerAttendance} puncte.", p);
    }

    public List<Purchase> HistoryFor(int userId)
    {
        using var db = new AppDbContext();
        return db.Purchases
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.PurchasedAt)
            .ToList();
    }
}
