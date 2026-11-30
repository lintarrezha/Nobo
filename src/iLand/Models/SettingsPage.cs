namespace iLand.Models;

/// <summary>
/// Halaman (kategori) di menu samping jendela Settings.
/// Menambah halaman baru = tambah nilai di sini, satu SettingsNavItem di SettingsViewModel, satu ViewModel halaman
/// (didaftarkan di App.xaml.cs), dan satu DataTemplate di SettingsWindow.xaml.
/// Island dipecah menjadi tiga sub-halaman: Island (Display and Shape), IslandTabs, dan IslandBehavior.
/// Nilai Island dipertahankan untuk "halaman pertama grup Island".
/// </summary>
public enum SettingsPage
{
    Island,
    MusicLyrics,
    MeetingAlerts,
    Capture,
    General,
    About,
    IslandTabs,
    IslandBehavior
}
