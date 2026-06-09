using System;
using System.Collections.Generic;

namespace SportsClubManager.Models;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    /// <summary>Hash PBKDF2 (nu se salveaza niciodata parola in clar).</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public Role Role { get; set; } = Role.Subscriber;

    // ----- Sistemul de "Achievements" / loialitate -----
    /// <summary>Punctele acumulate din cumparari si prezente.</summary>
    public int Points { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Istoricul cumpararilor utilizatorului.
    public List<Purchase> Purchases { get; set; } = new();
}
