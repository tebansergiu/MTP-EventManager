using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SportsClubManager.ViewModels;

namespace SportsClubManager.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => Wire();
        Wire();
    }

    private void Wire()
    {
        if (DataContext is LoginViewModel vm)
            vm.OnLoggedIn = OpenMain;
    }

    private void OpenMain()
    {
        var mainVm = new MainWindowViewModel();
        var main = new MainWindow { DataContext = mainVm };
        mainVm.OnLogout = () =>
        {
            var login = new LoginWindow { DataContext = new LoginViewModel() };
            login.Show();
            main.Close();
        };
        main.Show();
        Close();
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
