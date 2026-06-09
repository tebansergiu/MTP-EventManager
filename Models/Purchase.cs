using System;

namespace SportsClubManager.Models;

public enum PurchaseType
{
    Ticket,
    Subscription
}

/// <summary>
/// Inregistreaza o cumparare (bilet sau abonament), pretul aplicat dupa reducere
/// si punctele castigate. Sta la baza istoricului si a sistemului de loialitate.
/// </summary>
public class Purchase
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public PurchaseType Type { get; set; }

    // Pentru bilete:
    public int? EventId { get; set; }
    public SportEvent? Event { get; set; }

    // Pentru abonamente:
    public int? SubscriptionPlanId { get; set; }
    public SubscriptionPlan? SubscriptionPlan { get; set; }

    public decimal BasePrice { get; set; }
    public int DiscountPercent { get; set; }
    public decimal FinalPrice { get; set; }
    public int PointsEarned { get; set; }

    public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Valabil pana la (doar pentru abonamente).</summary>
    public DateTime? ValidUntil { get; set; }

    /// <summary>Marcat ca "prezent" la eveniment (aduce puncte suplimentare).</summary>
    public bool Attended { get; set; }
}
