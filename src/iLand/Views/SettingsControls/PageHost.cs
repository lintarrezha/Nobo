using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using iLand.Helpers;

namespace iLand.Views.SettingsControls;

/// <summary>
/// Tempat halaman Settings tampil. Saat Page berganti: halaman lama memudar keluar dengan cepat, lalu halaman baru memudar masuk
/// sedikit tertunda (tanpa geser). Waktu dan kurva dari MotionTokens (SettingsPageOutMs, SettingsPageInMs, SettingsPageInDelayMs).
/// Dengan urutan ini kedua halaman tidak pernah sama-sama setengah transparan di atas satu sama lain, jadi teks tidak "berhantu".
/// Tampilan halaman dipilih lewat DataTemplate di jendela (tipe ViewModel halaman menentukan tampilannya).
///
/// Dua lapis ContentPresenter bergantian. Hanya halaman yang tampil (dan halaman lama selama memudar) yang ada di memori:
/// tampilan halaman dibuat saat dibuka dan dilepas setelah ditinggalkan. Tanpa gerak jika gerak dikurangi.
/// Aturan animasi: animasi keluar memakai FillBehavior.Stop dengan nilai awal eksplisit (nilai akhir 0 dipasang sebagai nilai lokal);
/// animasi masuk punya jeda, jadi nilai lokal awalnya 0 dan setelah selesai animasinya dilepas lalu nilai 1 dipasang.
/// Bila pengguna pindah halaman lagi di tengah transisi, opasitas halaman yang sedang tampil dibaca dulu agar memudar keluar
/// dari nilai itu (tanpa loncat).
/// </summary>
public sealed class PageHost : Grid
{
    public static readonly DependencyProperty PageProperty = DependencyProperty.Register(
        nameof(Page), typeof(object), typeof(PageHost),
        new PropertyMetadata(null, (d, e) => ((PageHost)d).OnPageChanged(e.NewValue)));

    private readonly ContentPresenter[] _layers = { new(), new() };
    private int _front;
    private int _version;

    public PageHost()
    {
        foreach (ContentPresenter layer in _layers)
        {
            Children.Add(layer);
        }
    }

    /// <summary>ViewModel halaman yang sedang tampil.</summary>
    public object? Page
    {
        get => GetValue(PageProperty);
        set => SetValue(PageProperty, value);
    }

    private void OnPageChanged(object? page)
    {
        int version = ++_version;

        ContentPresenter oldLayer = _layers[_front];
        _front = 1 - _front;
        ContentPresenter newLayer = _layers[_front];

        // Baca opasitas yang sedang terlihat SEBELUM animasi dihentikan (mungkin transisi sebelumnya belum selesai).
        double oldFrom = oldLayer.Opacity;

        oldLayer.BeginAnimation(OpacityProperty, null);
        newLayer.BeginAnimation(OpacityProperty, null);

        newLayer.Content = page;
        newLayer.IsHitTestVisible = true;
        oldLayer.IsHitTestVisible = false;

        bool animate = IsLoaded && IsVisible && !MotionTokens.ReducedMotion
                       && oldLayer.Content is not null && page is not null;
        if (!animate)
        {
            newLayer.Opacity = 1;
            oldLayer.Content = null;
            return;
        }

        // Halaman lama: memudar keluar dari opasitasnya sekarang menuju 0 (nilai lokal akhir 0, animasi hanya efek perjalanan).
        oldLayer.Opacity = 0;
        var fadeOut = new DoubleAnimation(oldFrom, 0, TimeSpan.FromMilliseconds(MotionTokens.SettingsPageOutMs))
        {
            EasingFunction = MotionTokens.ContentOutEase,
            FillBehavior = FillBehavior.Stop
        };
        fadeOut.Completed += (_, _) =>
        {
            if (version == _version)
            {
                oldLayer.Content = null; // lepas halaman lama dari memori setelah selesai memudar
            }
        };
        oldLayer.BeginAnimation(OpacityProperty, fadeOut);

        // Halaman baru: tersembunyi (0) selama jeda, lalu memudar masuk. Setelah selesai animasi dilepas dan nilai 1 dipasang.
        newLayer.Opacity = 0;
        var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(MotionTokens.SettingsPageInMs))
        {
            BeginTime = TimeSpan.FromMilliseconds(MotionTokens.SettingsPageInDelayMs),
            EasingFunction = MotionTokens.ContentInEase
        };
        fadeIn.Completed += (_, _) =>
        {
            if (version == _version)
            {
                newLayer.BeginAnimation(OpacityProperty, null);
                newLayer.Opacity = 1;
            }
        };
        newLayer.BeginAnimation(OpacityProperty, fadeIn);
    }
}
