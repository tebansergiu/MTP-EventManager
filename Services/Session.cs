using SportsClubManager.Models;

namespace SportsClubManager.Services;

/// <summary>
/// Pastreaza utilizatorul autentificat curent. Expune scurtaturi pentru drepturi,
/// folosite peste tot in UI pentru a ascunde/afisa butoane in functie de rol.
/// </summary>
public class Session
{
    public static Session Current { get; } = new();

    public User? User { get; private set; }

    public void SignIn(User user) => User = user;
    public void SignOut() => User = null;

    public bool IsAdmin => User?.Role == Role.Admin;
    public bool IsMember => User?.Role == Role.Member;
    public bool IsSubscriber => User?.Role == Role.Subscriber;

    /// <summary>Doar adminul poate adauga / edita / sterge.</summary>
    public bool CanModify => IsAdmin;

    /// <summary>Adminul si membrul pot vedea tot; abonatul vede doar partea de magazin.</summary>
    public bool CanSeeEverything => IsAdmin || IsMember;

    /// <summary>Doar abonatul cumpara (sau adminul, pentru testare).</summary>
    public bool CanPurchase => IsSubscriber || IsAdmin;
}
