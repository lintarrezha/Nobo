using CommunityToolkit.Mvvm.ComponentModel;

namespace iLand.Models;

/// <summary>Jenis baris di menu samping Settings.</summary>
public enum SettingsNavKind
{
    /// <summary>Halaman biasa (ikon + judul).</summary>
    Item,

    /// <summary>Judul grup (ikon + judul). Diklik = memilih sub-item pertamanya. Tidak pernah menjadi halaman sendiri.</summary>
    Header,

    /// <summary>Sub-item di bawah judul grup (tanpa ikon, menjorok).</summary>
    Child
}

/// <summary>
/// Satu baris di menu samping Settings. IconKey = nama ikon StreamGeometry di Navigation.xaml (misalnya "IconIsland").
/// IsGroupActive hanya bermakna untuk Header: true bila salah satu sub-itemnya sedang dipilih (judul grup tampil menebal dan berikon biru).
/// </summary>
public sealed partial class SettingsNavItem : ObservableObject
{
    public SettingsNavItem(SettingsPage page, string title, string iconKey, SettingsNavKind kind = SettingsNavKind.Item)
    {
        Page = page;
        Title = title;
        IconKey = iconKey;
        Kind = kind;
    }

    public SettingsPage Page { get; }

    public string Title { get; }

    public string IconKey { get; }

    public SettingsNavKind Kind { get; }

    [ObservableProperty]
    private bool _isGroupActive;
}
