using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace iLand.Helpers;

/// <summary>
/// Gerak toggle di jendela Settings (dipasang lewat Style: helpers:SettingsToggleMotion.Enabled="True").
/// Aturan: bulatan HANYA bergerak halus bila perubahan datang dari pengguna (klik mouse atau tombol Space/Enter).
/// Semua perubahan lain (nilai awal dari binding saat halaman dibuat, perubahan dari kode) langsung dipasang tanpa gerak.
/// Dengan begitu pindah halaman lewat menu samping tidak memicu bulatan yang meluncur dari kiri ke kanan.
/// Bagian template yang digerakkan: TranslateTransform "ThumbShift" dan SolidColorBrush "TrackBrush" (lihat SettingsToggleStyle).
/// </summary>
public static class SettingsToggleMotion
{
    // Jarak geser bulatan (lebar jalur 44 dikurangi bulatan 22 dikurangi dua kali margin 2).
    private const double ThumbTravel = 18;

    public static readonly DependencyProperty EnabledProperty = DependencyProperty.RegisterAttached(
        "Enabled", typeof(bool), typeof(SettingsToggleMotion), new PropertyMetadata(false, OnEnabledChanged));

    // Penanda singkat: perubahan yang sedang terjadi berasal dari input pengguna.
    private static readonly DependencyProperty UserInputProperty = DependencyProperty.RegisterAttached(
        "UserInput", typeof(bool), typeof(SettingsToggleMotion), new PropertyMetadata(false));

    public static bool GetEnabled(DependencyObject d) => (bool)d.GetValue(EnabledProperty);

    public static void SetEnabled(DependencyObject d, bool value) => d.SetValue(EnabledProperty, value);

    private static void OnEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not ToggleButton toggle)
        {
            return;
        }

        // Event dilepas dulu agar tidak terpasang dua kali bila style diterapkan ulang.
        Detach(toggle);
        if ((bool)e.NewValue)
        {
            toggle.Loaded += OnLoaded;
            toggle.Checked += OnStateChanged;
            toggle.Unchecked += OnStateChanged;
            toggle.Indeterminate += OnStateChanged;
            toggle.PreviewMouseLeftButtonUp += OnUserInput;
            toggle.PreviewKeyUp += OnUserInput;
        }
    }

    private static void Detach(ToggleButton toggle)
    {
        toggle.Loaded -= OnLoaded;
        toggle.Checked -= OnStateChanged;
        toggle.Unchecked -= OnStateChanged;
        toggle.Indeterminate -= OnStateChanged;
        toggle.PreviewMouseLeftButtonUp -= OnUserInput;
        toggle.PreviewKeyUp -= OnUserInput;
    }

    private static void OnLoaded(object sender, RoutedEventArgs e) => Apply((ToggleButton)sender, animate: false);

    private static void OnUserInput(object sender, RoutedEventArgs e)
    {
        var toggle = (ToggleButton)sender;
        if (e is KeyEventArgs key && key.Key != Key.Space && key.Key != Key.Enter)
        {
            return;
        }

        toggle.SetValue(UserInputProperty, true);

        // Checked/Unchecked dipicu sinkron di dalam penanganan input yang sama,
        // jadi penanda cukup dibiarkan sampai antrean berikutnya.
        toggle.Dispatcher.BeginInvoke(DispatcherPriority.Background,
            new Action(() => toggle.SetValue(UserInputProperty, false)));
    }

    private static void OnStateChanged(object sender, RoutedEventArgs e)
    {
        var toggle = (ToggleButton)sender;
        bool fromUser = (bool)toggle.GetValue(UserInputProperty);
        Apply(toggle, animate: fromUser && toggle.IsLoaded && !MotionTokens.ReducedMotion);
    }

    private static void Apply(ToggleButton toggle, bool animate)
    {
        toggle.ApplyTemplate();
        if (toggle.Template?.FindName("ThumbShift", toggle) is not TranslateTransform shift
            || toggle.Template.FindName("TrackBrush", toggle) is not SolidColorBrush track)
        {
            return;
        }

        bool on = toggle.IsChecked == true;
        double targetX = on ? ThumbTravel : 0;
        var targetColor = (Color)toggle.FindResource(on ? "SettingsToggleOnColor" : "SettingsToggleOffColor");

        double fromX = shift.X;
        Color fromColor = track.Color;

        // Lepas animasi lama dulu, baru atur nilai dasar (animasi yang di-hold menimpa nilai lokal).
        shift.BeginAnimation(TranslateTransform.XProperty, null);
        track.BeginAnimation(SolidColorBrush.ColorProperty, null);
        shift.X = targetX;
        track.Color = targetColor;

        if (!animate)
        {
            return;
        }

        shift.BeginAnimation(TranslateTransform.XProperty,
            new DoubleAnimation(fromX, targetX, MotionTokens.SettingsToggleDuration)
            {
                EasingFunction = MotionTokens.SettingsToggleEase
            });
        track.BeginAnimation(SolidColorBrush.ColorProperty,
            new ColorAnimation(fromColor, targetColor, MotionTokens.SettingsToggleDuration)
            {
                EasingFunction = MotionTokens.SettingsToggleEase
            });
    }
}
