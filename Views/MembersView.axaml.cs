using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SportsClubManager.Views;

public partial class MembersView : UserControl
{
    public MembersView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
