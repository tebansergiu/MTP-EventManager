namespace SportsClubManager.Models;

/// <summary>
/// Cele trei tipuri de utilizatori cerute in proiect.
/// </summary>
public enum Role
{
    /// <summary>Are toate drepturile (CRUD complet pe tot).</summary>
    Admin,

    /// <summary>Nu poate adauga / sterge / edita nimic, dar vede tot.</summary>
    Member,

    /// <summary>Vede doar evenimentele urmatoare + preturi si poate cumpara.</summary>
    Subscriber
}
