using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportsClubManager.Data;
using SportsClubManager.Models;
using SportsClubManager.Services;

namespace SportsClubManager.ViewModels;

public partial class ShopViewModel : ViewModelBase
{
    private readonly EventService _events = new();
    private readonly PurchaseService _purchases = new();

    public ObservableCollection<SportEvent> UpcomingEvents { get; } = new();
    public ObservableCollection<SubscriptionPlan> Plans { get; } = new();

    [ObservableProperty] private SportEvent? _selectedEvent;
    [ObservableProperty] private SubscriptionPlan? _selectedPlan;
    [ObservableProperty] private string? _status;

    // Info loialitate afisate in magazin.
    [ObservableProperty] private int _points;
    [ObservableProperty] private int _discount;
    [ObservableProperty] private string _tier = string.Empty;

    public ShopViewModel()
    {
        // Abonatul vede DOAR evenimentele urmatoare.
        foreach (var e in _events.Query(null, EventSort.DataCrescator, onlyUpcoming: true))
            UpcomingEvents.Add(e);

        using (var db = new AppDbContext())
            foreach (var p in db.SubscriptionPlans.ToList())
                Plans.Add(p);

        RefreshLoyalty();
    }

    private void RefreshLoyalty()
    {
        using var db = new AppDbContext();
        var u = db.Users.Find(Session.Current.User!.Id)!;
        Session.Current.SignIn(u); // reincarca punctele actualizate
        Points = u.Points;
        Discount = AchievementService.GetDiscountPercent(u.Points);
        Tier = AchievementService.GetTierName(u.Points);
    }

    [RelayCommand]
    private void BuyTicket()
    {
        if (SelectedEvent is null) { Status = "Selectati un eveniment."; return; }
        var r = _purchases.BuyTicket(Session.Current.User!.Id, SelectedEvent.Id);
        Status = r.Message;
        RefreshLoyalty();
        ReloadEvents();
    }

    [RelayCommand]
    private void BuySubscription()
    {
        if (SelectedPlan is null) { Status = "Selectati un abonament."; return; }
        var r = _purchases.BuySubscription(Session.Current.User!.Id, SelectedPlan.Id);
        Status = r.Message;
        RefreshLoyalty();
    }

    private void ReloadEvents()
    {
        UpcomingEvents.Clear();
        foreach (var e in _events.Query(null, EventSort.DataCrescator, onlyUpcoming: true))
            UpcomingEvents.Add(e);
    }
}
