using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsClubManager.Models;

public class SportEvent
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Sport { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.Now;

    public decimal TicketPrice { get; set; }

    public int Capacity { get; set; } = 100;

    public int TicketsSold { get; set; }

    // Proprietati calculate (nu se salveaza in baza de date).
    [NotMapped]
    public bool IsUpcoming => Date >= DateTime.Now;

    [NotMapped]
    public int TicketsAvailable => Math.Max(0, Capacity - TicketsSold);

    [NotMapped]
    public bool SoldOut => TicketsAvailable <= 0;
}
