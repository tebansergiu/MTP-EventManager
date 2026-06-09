using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using SportsClubManager.ViewModels;

namespace SportsClubManager;

/// <summary>
/// Convertie automata ViewModel -&gt; View dupa conventie de nume:
/// "EventsViewModel" -&gt; "EventsView".
/// </summary>
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? data)
    {
        if (data is null) return null;

        var name = data.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
        var type = Type.GetType(name);

        if (type != null)
            return (Control)Activator.CreateInstance(type)!;

        return new TextBlock { Text = "Nu am gasit View pentru: " + name };
    }

    public bool Match(object? data) => data is ViewModelBase;
}
