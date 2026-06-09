using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SportsClubManager.Views;

public partial class ShopView : UserControl
{
    public ShopView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
