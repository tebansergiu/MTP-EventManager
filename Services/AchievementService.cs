namespace SportsClubManager.Services;

/// <summary>
/// Sistemul de "Achievements". Acorda puncte pentru activitate (cumparari, prezenta)
/// si transforma punctele acumulate in reduceri de 5% sau 10%.
///
/// Praguri (modificabile aici):
///   &gt;= 50 puncte  -&gt; 5%
///   &gt;= 150 puncte -&gt; 10%
/// </summary>
public static class AchievementService
{
    // Cate puncte se acorda pentru fiecare actiune.
    public const int PointsPerTicket = 10;
    public const int PointsPerSubscription = 50;
    public const int PointsPerAttendance = 5;

    // Praguri pentru reduceri.
    public const int Tier5Threshold = 50;
    public const int Tier10Threshold = 150;

    /// <summary>Procentul de reducere pentru numarul de puncte dat.</summary>
    public static int GetDiscountPercent(int points)
    {
        if (points >= Tier10Threshold) return 10;
        if (points >= Tier5Threshold) return 5;
        return 0;
    }

    /// <summary>Numele "nivelului" pentru afisare.</summary>
    public static string GetTierName(int points)
    {
        if (points >= Tier10Threshold) return "Aur (10% reducere)";
        if (points >= Tier5Threshold) return "Argint (5% reducere)";
        return "Bronz (fara reducere)";
    }

    /// <summary>Cate puncte mai sunt necesare pana la urmatorul nivel (0 daca e la maxim).</summary>
    public static int PointsToNextTier(int points)
    {
        if (points < Tier5Threshold) return Tier5Threshold - points;
        if (points < Tier10Threshold) return Tier10Threshold - points;
        return 0;
    }
}
