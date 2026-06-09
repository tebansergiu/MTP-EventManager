using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportsClubManager.Services;

namespace SportsClubManager.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase _currentPage;

    public string UserDisplay { get; }
    public string RoleDisplay { get; }

    // Vizibilitatea sectiunilor in functie de rol.
    public bool ShowEvents => Session.Current.CanSeeEverything; // admin + membru
    public bool ShowShop => Session.Current.CanPurchase;        // abonat (+ admin pt test)
    public bool ShowMembers => Session.Current.IsAdmin;         // doar admin
    public bool ShowProfile => Session.Current.IsSubscriber;    // profilul de loialitate

    /// <summary>Apelat de fereastra pentru a reveni la login dupa deconectare.</summary>
    public System.Action? OnLogout { get; set; }

    public MainWindowViewModel()
    {
        var u = Session.Current.User!;
        UserDisplay = u.FullName;
        RoleDisplay = u.Role.ToString();

        // Pagina initiala in functie de rol.
        _currentPage = Session.Current.IsSubscriber
            ? new ShopViewModel()
            : new EventsViewModel();
    }

    [RelayCommand] private void GoEvents() => CurrentPage = new EventsViewModel();
    [RelayCommand] private void GoShop() => CurrentPage = new ShopViewModel();
    [RelayCommand] private void GoMembers() => CurrentPage = new MembersViewModel();
    [RelayCommand] private void GoProfile() => CurrentPage = new ProfileViewModel();

    [RelayCommand]
    private void Logout()
    {
        Session.Current.SignOut();
        OnLogout?.Invoke();
    }
}
