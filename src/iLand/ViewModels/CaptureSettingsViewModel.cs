using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using iLand.Interfaces;
using Microsoft.Win32;

namespace iLand.ViewModels;

/// <summary>Halaman Capture: folder screenshot, suara rekam layar, dan penyembunyian island dari screenshot dan rekaman.</summary>
public sealed partial class CaptureSettingsViewModel : SettingsPageViewModel
{
    [ObservableProperty] private bool _recordSystemAudio;
    [ObservableProperty] private bool _recordMicrophone;
    [ObservableProperty] private bool _hideFromScreenshots;

    // Kosong = folder bawaan (Pictures\Nobo). Tombol Reset hanya aktif jika folder pilihan sudah diisi.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScreenshotFolderText))]
    [NotifyCanExecuteChangedFor(nameof(ResetScreenshotFolderCommand))]
    private string _screenshotFolder = string.Empty;

    public CaptureSettingsViewModel(ISettingsService settingsService) : base(settingsService)
    {
        Load(() =>
        {
            RecordSystemAudio = Current.RecordSystemAudio;
            RecordMicrophone = Current.RecordMicrophone;
            HideFromScreenshots = Current.HideFromScreenshots;
            ScreenshotFolder = Current.ScreenshotFolder;
        });
    }

    private static string DefaultFolder { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Nobo");

    /// <summary>Teks yang ditampilkan di bawah judul baris: folder pilihan, atau folder bawaan dengan keterangan.</summary>
    public string ScreenshotFolderText => string.IsNullOrWhiteSpace(ScreenshotFolder)
        ? $"{DefaultFolder} (default)"
        : ScreenshotFolder;

    partial void OnRecordSystemAudioChanged(bool value) => Update(s => s.RecordSystemAudio = value);
    partial void OnRecordMicrophoneChanged(bool value) => Update(s => s.RecordMicrophone = value);
    partial void OnHideFromScreenshotsChanged(bool value) => Update(s => s.HideFromScreenshots = value);
    partial void OnScreenshotFolderChanged(string value) => Update(s => s.ScreenshotFolder = value);

    // ChooseScreenshotFolder -> ChooseScreenshotFolderCommand (dibuat otomatis oleh [RelayCommand]).
    [RelayCommand]
    private void ChooseScreenshotFolder()
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Choose where screenshots are saved",
            Multiselect = false
        };

        string start = string.IsNullOrWhiteSpace(ScreenshotFolder) ? DefaultFolder : ScreenshotFolder;
        if (Directory.Exists(start))
        {
            dialog.InitialDirectory = start;
        }

        Window? owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(window => window.IsActive);
        bool? accepted = owner is null ? dialog.ShowDialog() : dialog.ShowDialog(owner);
        if (accepted == true && !string.IsNullOrWhiteSpace(dialog.FolderName))
        {
            ScreenshotFolder = dialog.FolderName;
        }
    }

    private bool HasCustomFolder() => !string.IsNullOrWhiteSpace(ScreenshotFolder);

    [RelayCommand(CanExecute = nameof(HasCustomFolder))]
    private void ResetScreenshotFolder() => ScreenshotFolder = string.Empty;
}
