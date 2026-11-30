using System.Windows.Controls;

namespace iLand.Views.SettingsPages;

/// <summary>Sub-halaman Island: layar, bentuk, skala, dan tampilan (dengan pratinjau langsung), serta tips pemakaian. DataContext-nya IslandSettingsViewModel (lewat pembungkus).</summary>
public partial class IslandDisplayPage : UserControl
{
    public IslandDisplayPage()
    {
        InitializeComponent();
    }
}
