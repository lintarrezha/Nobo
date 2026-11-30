namespace iLand.ViewModels;

// Tiga sub-halaman Island memakai SATU IslandSettingsViewModel yang sama (supaya pengaturan tidak terduplikasi dan nilai
// tetap sinkron). Pembungkus kecil di bawah ini hanya menjadi "kunci" bagi DataTemplate di SettingsWindow.xaml:
// tiap jenis pembungkus dipetakan ke satu tampilan. Tampilannya mengambil pengaturan lewat properti Island.

/// <summary>Sub-halaman Island: Display and Shape.</summary>
public sealed record IslandDisplayPageModel(IslandSettingsViewModel Island);

/// <summary>Sub-halaman Island: Tabs.</summary>
public sealed record IslandTabsPageModel(IslandSettingsViewModel Island);

/// <summary>Sub-halaman Island: Behavior.</summary>
public sealed record IslandBehaviorPageModel(IslandSettingsViewModel Island);
