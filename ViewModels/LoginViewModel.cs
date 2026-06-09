using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportsClubManager.Services;

namespace SportsClubManager.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly AuthService _auth = new();

    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string? _error;

    /// <summary>Setat de fereastra de login pentru a deschide aplicatia dupa autentificare.</summary>
    public System.Action? OnLoggedIn { get; set; }

    [RelayCommand]
    private void Login()
    {
        Error = null;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            Error = "Completati utilizatorul si parola.";
            return;
        }

        var user = _auth.Login(Username.Trim(), Password);
        if (user is null)
        {
            Error = "Utilizator sau parola incorecte.";
            return;
        }

        Session.Current.SignIn(user);
        OnLoggedIn?.Invoke();
    }
}
