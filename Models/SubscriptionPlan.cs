namespace SportsClubManager.Models;

/// <summary>
/// Un tip de abonament pe care un Subscriber il poate cumpara
/// (ex: "Lunar", "Trimestrial", "Anual").
/// </summary>
public class SubscriptionPlan
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int DurationDays { get; set; }

    public decimal Price { get; set; }

    public string Description { get; set; } = string.Empty;
}
