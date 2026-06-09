using System.Linq;
using SportsClubManager.Data;
using SportsClubManager.Models;

namespace SportsClubManager.Services;

public class AuthService
{
    /// <summary>Returneaza utilizatorul daca username + parola sunt corecte, altfel null.</summary>
    public User? Login(string username, string password)
    {
        using var db = new AppDbContext();
        var user = db.Users.FirstOrDefault(u => u.Username == username);
        if (user is null) return null;
        return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }

    public bool UsernameExists(string username)
    {
        using var db = new AppDbContext();
        return db.Users.Any(u => u.Username == username);
    }

    /// <summary>Creeaza un cont nou (folosit de admin pentru a adauga abonati/membri).</summary>
    public User Register(string username, string password, string fullName, Role role)
    {
        using var db = new AppDbContext();
        var user = new User
        {
            Username = username,
            FullName = fullName,
            Role = role,
            PasswordHash = PasswordHasher.Hash(password)
        };
        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }
}
