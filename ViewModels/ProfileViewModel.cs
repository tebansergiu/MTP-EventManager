using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using SportsClubManager.Data;
using SportsClubManager.Models;
using SportsClubManager.Services;

namespace SportsClubManager.ViewModels;

public partial class ProfileViewModel : ViewModelBase
{
    private readonly PurchaseService _purchases = new();

    [ObservableProperty] private int _points;
    [ObservableProperty] private int _discount;
    [ObservableProperty] private string _tier = string.Empty;
    [ObservableProperty] private int _pointsToNext;

    public ObservableCollection<Purchase> History { get; } = new();

    public ProfileViewModel()
    {
        using (var db = new AppDbContext())
        {
            var u = db.Users.Find(Session.Current.User!.Id)!;
            Points = u.Points;
        }

        Discount = AchievementService.GetDiscountPercent(Points);
        Tier = AchievementService.GetTierName(Points);
        PointsToNext = AchievementService.PointsToNextTier(Points);

        foreach (var p in _purchases.HistoryFor(Session.Current.User!.Id))
            History.Add(p);
    }
}
