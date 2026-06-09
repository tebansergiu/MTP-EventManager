using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using SportsClubManager.ViewModels;

namespace SportsClubManager.Views;

public partial class EventsView : UserControl
{
    public EventsView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private async void OnExport(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not EventsViewModel vm) return;
        var top = TopLevel.GetTopLevel(this);
        if (top is null) return;

        var file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Export evenimente",
            SuggestedFileName = "evenimente",
            FileTypeChoices = new List<FilePickerFileType>
            {
                new("CSV") { Patterns = new[] { "*.csv" } },
                new("JSON") { Patterns = new[] { "*.json" } }
            }
        });

        if (file is null) return;
        var path = file.Path.LocalPath;

        if (path.EndsWith(".json"))
            vm.ImportExport.ExportEventsJson(path);
        else
            vm.ImportExport.ExportEventsCsv(path);

        vm.Status = "Export realizat: " + path;
    }

    private async void OnImport(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not EventsViewModel vm) return;
        var top = TopLevel.GetTopLevel(this);
        if (top is null) return;

        var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Import evenimente",
            AllowMultiple = false,
            FileTypeFilter = new List<FilePickerFileType>
            {
                new("CSV / JSON") { Patterns = new[] { "*.csv", "*.json" } }
            }
        });

        var file = files.FirstOrDefault();
        if (file is null) return;
        var path = file.Path.LocalPath;

        var count = path.EndsWith(".json")
            ? vm.ImportExport.ImportEventsJson(path)
            : vm.ImportExport.ImportEventsCsv(path);

        vm.Reload();
        vm.Status = $"Import realizat: {count} evenimente.";
    }
}
