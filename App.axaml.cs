using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SportsClubManager.Data;
using SportsClubManager.ViewModels;
using SportsClubManager.Views;

namespace SportsClubManager;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        // Creeaza baza de date SQLite + datele demo la prima rulare.
        DbSeeder.EnsureSeeded();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new LoginWindow
            {
                DataContext = new LoginViewModel()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
