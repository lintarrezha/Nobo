using System.Windows;
using System.Windows.Controls;
using iLand.Models;

namespace iLand.Views.SettingsControls;

/// <summary>
/// Memilih gaya kontainer ListBoxItem di menu samping Settings: sub-item (Kind = Child) memakai ChildStyle
/// (menjorok, tanpa ikon, dengan garis di kiri), baris lain (halaman biasa dan judul grup) memakai ItemStyle.
/// Dipasang di SettingsWindow.xaml lewat ListBox.ItemContainerStyleSelector.
/// </summary>
public sealed class SettingsNavStyleSelector : StyleSelector
{
    public Style? ItemStyle { get; set; }

    public Style? ChildStyle { get; set; }

    public override Style? SelectStyle(object item, DependencyObject container)
    {
        return item is SettingsNavItem { Kind: SettingsNavKind.Child } ? ChildStyle : ItemStyle;
    }
}
