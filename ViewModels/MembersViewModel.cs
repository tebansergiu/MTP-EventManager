using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportsClubManager.Data;
using SportsClubManager.Models;
using SportsClubManager.Services;

namespace SportsClubManager.ViewModels;

public partial class MembersViewModel : ViewModelBase
{
    private readonly AuthService _auth = new();

    public ObservableCollection<User> Users { get; } = new();
    public Role[] Roles { get; } = (Role[])System.Enum.GetValues(typeof(Role));

    [ObservableProperty] private string _newUsername = string.Empty;
    [ObservableProperty] private string _newPassword = string.Empty;
    [ObservableProperty] private string _newFullName = string.Empty;
    [ObservableProperty] private Role _newRole = Role.Subscriber;
    [ObservableProperty] private string? _status;
    [ObservableProperty] private User? _selectedUser;

    public bool CanModify => Session.Current.IsAdmin;

    public MembersViewModel() => Reload();

    public void Reload()
    {
        using var db = new AppDbContext();
        Users.Clear();
        foreach (var u in db.Users.OrderBy(u => u.Username).ToList())
            Users.Add(u);
    }

    [RelayCommand]
    private void AddUser()
    {
        if (!CanModify) return;
        if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewPassword))
        {
            Status = "Completati utilizatorul si parola.";
            return;
        }
        if (_auth.UsernameExists(NewUsername.Trim()))
        {
            Status = "Utilizatorul exista deja.";
            return;
        }

        _auth.Register(NewUsername.Trim(), NewPassword, NewFullName, NewRole);
        Status = $"Cont creat: {NewUsername} ({NewRole}).";
        NewUsername = NewPassword = NewFullName = string.Empty;
        NewRole = Role.Subscriber;
        Reload();
    }

    [RelayCommand]
    private void DeleteUser()
    {
        if (!CanModify || SelectedUser is null) return;
        if (SelectedUser.Id == Session.Current.User!.Id)
        {
            Status = "Nu va puteti sterge propriul cont.";
            return;
        }

        using var db = new AppDbContext();
        var u = db.Users.Find(SelectedUser.Id);
        if (u is not null)
        {
            db.Users.Remove(u);
            db.SaveChanges();
        }
        Status = $"Sters: {SelectedUser.Username}";
        Reload();
    }
}
