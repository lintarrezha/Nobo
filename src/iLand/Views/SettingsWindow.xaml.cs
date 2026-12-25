using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using iLand.Helpers;
using iLand.Models;
using iLand.ViewModels;

namespace iLand.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        // Handle window baru ada setelah SourceInitialized, jadi title bar terang dipasang di sana.
        SourceInitialized += OnSourceInitialized;

        // Posisi awal indikator dipasang langsung (tanpa gerak) setelah item menu selesai dibuat.
        Loaded += (_, _) => MoveNavIndicator(animate: false);

        // Bila ukuran daftar berubah (misalnya skala DPI), pil dipasang ulang tanpa gerak.
        Nav.SizeChanged += (_, _) => MoveNavIndicator(animate: false);
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        SourceInitialized -= OnSourceInitialized;
        WindowStyleHelper.ApplyLightTitleBar(this);
    }

    /// <summary>Tombol Support di menu samping: membuka halaman donasi (sukarela) di browser. Tombol nonaktif bila alamatnya kosong.</summary>
    private void Support_Click(object sender, RoutedEventArgs e)
    {
        AppInfo.TryOpenUrl(AppInfo.DonationUrl);
    }

    /// <summary>Tombol Check for updates di menu samping: pindah ke halaman General, tempat tombol pengecekan yang sebenarnya.</summary>
    private void CheckForUpdates_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel viewModel)
        {
            return;
        }

        foreach (SettingsNavItem item in viewModel.Items)
        {
            if (item.Page == SettingsPage.General && item.Kind == SettingsNavKind.Item)
            {
                viewModel.SelectedItem = item;
                break;
            }
        }
    }

    private void Nav_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Judul grup (Island) tidak pernah menjadi halaman: ViewModel langsung memindahkan pilihan ke sub-item pertama,
        // jadi pil tidak perlu bergerak ke judul grup sesaat.
        if (Nav.SelectedItem is SettingsNavItem { Kind: SettingsNavKind.Header })
        {
            return;
        }

        MoveNavIndicator(animate: IsLoaded);
    }

    /// <summary>
    /// Menggeser pil putih ke item terpilih. Posisi, lebar, dan tinggi dibaca dari item yang sebenarnya (bukan dihitung dari indeks),
    /// jadi sub-item yang menjorok dan lebih pendek tetap tepat. Tanpa gerak jika gerak dikurangi atau jendela belum tampil.
    /// </summary>
    private void MoveNavIndicator(bool animate, bool retried = false)
    {
        if (Nav.SelectedIndex < 0 || Nav.SelectedItem is SettingsNavItem { Kind: SettingsNavKind.Header })
        {
            return;
        }

        if (Nav.ItemContainerGenerator.ContainerFromIndex(Nav.SelectedIndex) is not FrameworkElement item || item.ActualHeight <= 0)
        {
            // Item belum selesai di-layout: coba sekali lagi setelah layout (tanpa gerak).
            if (!retried)
            {
                Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded,
                    new Action(() => MoveNavIndicator(animate: false, retried: true)));
            }

            return;
        }

        NavIndicator.Visibility = Visibility.Visible;
        Point origin = item.TransformToAncestor(NavHost).Transform(new Point(0, 0));
        double targetX = origin.X;
        double targetY = origin.Y;
        double targetWidth = item.ActualWidth;
        double targetHeight = item.ActualHeight;

        double fromX = NavIndicatorShift.X;
        double fromY = NavIndicatorShift.Y;
        double fromWidth = double.IsNaN(NavIndicator.Width) ? targetWidth : NavIndicator.Width;
        double fromHeight = NavIndicator.Height;

        // Lepas animasi lama dulu, baru atur nilai dasar (animasi yang di-hold menimpa nilai lokal).
        NavIndicatorShift.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, null);
        NavIndicatorShift.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, null);
        NavIndicator.BeginAnimation(WidthProperty, null);
        NavIndicator.BeginAnimation(HeightProperty, null);
        NavIndicatorShift.X = targetX;
        NavIndicatorShift.Y = targetY;
        NavIndicator.Width = targetWidth;
        NavIndicator.Height = targetHeight;

        if (!animate || MotionTokens.ReducedMotion)
        {
            return;
        }

        var duration = TimeSpan.FromMilliseconds(MotionTokens.IndicatorMs);
        NavIndicatorShift.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty,
            new DoubleAnimation(fromY, targetY, duration) { EasingFunction = MotionTokens.ResizeEase });
        if (Math.Abs(fromX - targetX) > 0.5)
        {
            NavIndicatorShift.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty,
                new DoubleAnimation(fromX, targetX, duration) { EasingFunction = MotionTokens.ResizeEase });
        }

        if (Math.Abs(fromWidth - targetWidth) > 0.5)
        {
            NavIndicator.BeginAnimation(WidthProperty,
                new DoubleAnimation(fromWidth, targetWidth, duration) { EasingFunction = MotionTokens.ResizeEase });
        }

        if (Math.Abs(fromHeight - targetHeight) > 0.5)
        {
            NavIndicator.BeginAnimation(HeightProperty,
                new DoubleAnimation(fromHeight, targetHeight, duration) { EasingFunction = MotionTokens.ResizeEase });
        }
    }
}
