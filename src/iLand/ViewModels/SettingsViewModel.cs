using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using iLand.Models;

namespace iLand.ViewModels;

/// <summary>
/// Cangkang jendela Settings: daftar halaman di menu samping dan halaman yang sedang tampil.
/// Pengaturan itu sendiri ada di ViewModel tiap halaman, yang dibuat HANYA saat halamannya pertama dibuka
/// (dan disimpan selama jendela terbuka, supaya nilai tidak hilang saat berpindah halaman).
/// </summary>
public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly IServiceProvider _services;
    private readonly Dictionary<SettingsPage, object> _pages = new();

    // IslandSettingsViewModel didaftarkan Transient, sedangkan tiga sub-halaman Island harus memakai satu instans yang sama.
    private IslandSettingsViewModel? _islandViewModel;

    /// <summary>
    /// Baris menu samping, urut seperti tampil. Island adalah judul grup dengan tiga sub-item
    /// (Display and Shape, Tabs, Behavior) yang semuanya memakai IslandSettingsViewModel yang sama.
    /// </summary>
    public IReadOnlyList<SettingsNavItem> Items { get; } = new[]
    {
        new SettingsNavItem(SettingsPage.Island, "Island", "IconIsland", SettingsNavKind.Header),
        new SettingsNavItem(SettingsPage.Island, "Display & Shape", string.Empty, SettingsNavKind.Child),
        new SettingsNavItem(SettingsPage.IslandTabs, "Tabs", string.Empty, SettingsNavKind.Child),
        new SettingsNavItem(SettingsPage.IslandBehavior, "Behavior", string.Empty, SettingsNavKind.Child),
        new SettingsNavItem(SettingsPage.MusicLyrics, "Music & Lyrics", "IconMusic"),
        new SettingsNavItem(SettingsPage.MeetingAlerts, "Meeting & Alerts", "IconAlerts"),
        new SettingsNavItem(SettingsPage.Capture, "Capture", "IconCapture"),
        new SettingsNavItem(SettingsPage.General, "General", "IconSettings"),
        new SettingsNavItem(SettingsPage.About, "About", "IconInfo")
    };

    [ObservableProperty]
    private SettingsNavItem? _selectedItem;

    /// <summary>ViewModel halaman yang sedang tampil. SettingsWindow.xaml memilih tampilannya lewat DataTemplate.</summary>
    [ObservableProperty]
    private object? _currentPage;

    public SettingsViewModel(IServiceProvider services)
    {
        _services = services;
        SelectedItem = Items[1]; // sub-item pertama grup Island (Display and Shape)
    }

    partial void OnSelectedItemChanged(SettingsNavItem? value)
    {
        if (value is { Kind: SettingsNavKind.Header })
        {
            // Klik pada judul grup = pindah ke sub-item pertamanya. Ditunda satu langkah: mengubah SelectedItem di dalam
            // penanganan perubahan yang sama tidak diteruskan ke ListBox oleh binding dua arah.
            SettingsNavItem? firstChild = Items.SkipWhile(item => item != value).Skip(1).FirstOrDefault();
            if (firstChild is not null)
            {
                System.Windows.Application.Current?.Dispatcher.BeginInvoke(new Action(() => SelectedItem = firstChild));
            }

            return;
        }

        foreach (SettingsNavItem item in Items)
        {
            if (item.Kind == SettingsNavKind.Header)
            {
                item.IsGroupActive = value is { Kind: SettingsNavKind.Child };
            }
        }

        CurrentPage = value is null ? null : GetPage(value.Page);
    }

    private object GetPage(SettingsPage page)
    {
        if (!_pages.TryGetValue(page, out object? viewModel))
        {
            viewModel = page switch
            {
                SettingsPage.Island => new IslandDisplayPageModel(GetIslandViewModel()),
                SettingsPage.IslandTabs => new IslandTabsPageModel(GetIslandViewModel()),
                SettingsPage.IslandBehavior => new IslandBehaviorPageModel(GetIslandViewModel()),
                SettingsPage.MusicLyrics => _services.GetRequiredService<MusicSettingsViewModel>(),
                SettingsPage.MeetingAlerts => _services.GetRequiredService<MeetingAlertsViewModel>(),
                SettingsPage.Capture => _services.GetRequiredService<CaptureSettingsViewModel>(),
                SettingsPage.General => _services.GetRequiredService<GeneralSettingsViewModel>(),
                SettingsPage.About => _services.GetRequiredService<AboutViewModel>(),
                _ => throw new ArgumentOutOfRangeException(nameof(page), page, "Halaman Settings belum tersedia.")
            };

            _pages[page] = viewModel;
        }

        return viewModel;
    }

    private IslandSettingsViewModel GetIslandViewModel()
    {
        return _islandViewModel ??= _services.GetRequiredService<IslandSettingsViewModel>();
    }
}
