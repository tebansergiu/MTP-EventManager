using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SportsClubManager.Models;
using SportsClubManager.Services;

namespace SportsClubManager.ViewModels;

public partial class EventsViewModel : ViewModelBase
{
    private readonly EventService _events = new();
    public ImportExportService ImportExport { get; } = new();

    public ObservableCollection<SportEvent> Events { get; } = new();

    public EventSort[] SortOptions { get; } =
        (EventSort[])Enum.GetValues(typeof(EventSort));

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private EventSort _selectedSort = EventSort.DataCrescator;
    [ObservableProperty] private SportEvent? _selectedEvent;
    [ObservableProperty] private string? _status;

    // Campuri formular (adaugare / editare).
    [ObservableProperty] private string _formName = string.Empty;
    [ObservableProperty] private string _formSport = string.Empty;
    [ObservableProperty] private string _formLocation = string.Empty;
    [ObservableProperty] private DateTimeOffset? _formDate = DateTimeOffset.Now;
    [ObservableProperty] private decimal _formPrice;
    [ObservableProperty] private int _formCapacity = 100;

    // Adminul vede butoanele de modificare; membrul – doar citire.
    public bool CanModify => Session.Current.CanModify;

    public EventsViewModel() => Reload();

    // Reincarca lista cand se schimba cautarea sau sortarea.
    partial void OnSearchTextChanged(string value) => Reload();
    partial void OnSelectedSortChanged(EventSort value) => Reload();

    // Cand se selecteaza un eveniment, populam formularul pentru editare.
    partial void OnSelectedEventChanged(SportEvent? value)
    {
        if (value is null) return;
        FormName = value.Name;
        FormSport = value.Sport;
        FormLocation = value.Location;
        FormDate = new DateTimeOffset(value.Date);
        FormPrice = value.TicketPrice;
        FormCapacity = value.Capacity;
    }

    public void Reload()
    {
        // Abonatul nu ajunge aici, dar pastram regula: doar adminul/membrul vad tot.
        bool onlyUpcoming = !Session.Current.CanSeeEverything;
        var list = _events.Query(SearchText, SelectedSort, onlyUpcoming);
        Events.Clear();
        foreach (var e in list) Events.Add(e);
    }

    [RelayCommand]
    private void Add()
    {
        if (!CanModify) return;
        var e = new SportEvent
        {
            Name = FormName,
            Sport = FormSport,
            Location = FormLocation,
            Date = FormDate?.DateTime ?? DateTime.Now,
            TicketPrice = FormPrice,
            Capacity = FormCapacity
        };
        _events.Add(e);
        Status = $"Adaugat: {e.Name}";
        ClearForm();
        Reload();
    }

    [RelayCommand]
    private void Update()
    {
        if (!CanModify || SelectedEvent is null) return;
        SelectedEvent.Name = FormName;
        SelectedEvent.Sport = FormSport;
        SelectedEvent.Location = FormLocation;
        SelectedEvent.Date = FormDate?.DateTime ?? SelectedEvent.Date;
        SelectedEvent.TicketPrice = FormPrice;
        SelectedEvent.Capacity = FormCapacity;
        _events.Update(SelectedEvent);
        Status = $"Modificat: {SelectedEvent.Name}";
        Reload();
    }

    [RelayCommand]
    private void Delete()
    {
        if (!CanModify || SelectedEvent is null) return;
        var name = SelectedEvent.Name;
        _events.Delete(SelectedEvent.Id);
        Status = $"Sters: {name}";
        ClearForm();
        Reload();
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedEvent = null;
        FormName = FormSport = FormLocation = string.Empty;
        FormDate = DateTimeOffset.Now;
        FormPrice = 0;
        FormCapacity = 100;
    }
}
