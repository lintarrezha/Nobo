using System.Windows.Controls;

namespace iLand.Views.SettingsPages;

/// <summary>Sub-halaman Island: tab mana yang tampil di island. Tab yang dimatikan benar-benar mematikan fiturnya. Home selalu aktif. DataContext-nya IslandSettingsViewModel (lewat pembungkus).</summary>
public partial class IslandTabsPage : UserControl
{
    public IslandTabsPage()
    {
        InitializeComponent();
    }
}
