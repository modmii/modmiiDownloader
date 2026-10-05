// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

using ModMiiDownloader.Model;
using ModMiiDownloader.Views;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace ModMiiDownloader;

public partial class App : Application
{
    private const string MutexName = @"Local\F06AB323-EA4D-4251-AED6-6C168D97ADDD";
    private Mutex? _appMutex;

    protected override void OnStartup(StartupEventArgs e)
    {
        _appMutex = new Mutex(true, MutexName, out bool isNewInstance);
        if (!isNewInstance)
        {
            _appMutex.Dispose();
            _appMutex = null;
            Shutdown(0);
            return;
        }

        // Workaround for Wine bug: https://bugs.winehq.org/show_bug.cgi?id=60173
        if (Platform.IsWine && Platform.IsWayland)
            RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
        // macOS has issues rendering via hardware too
        else if (Platform.IsMac)
            RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;

        base.OnStartup(e);

        try
        {
            LaunchMainWindow();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "start the downloader");
            MessageBox.Show(
                $"The downloader could not start.\n\n{ex.GetType().Name}: {ex.Message}",
                "ModMii", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_appMutex is not null)
        {
            _appMutex.ReleaseMutex();
            _appMutex.Dispose();
        }
        base.OnExit(e);
    }

    private void LaunchMainWindow()
    {
        DownloaderConfig config;
        try
        {
            config = DownloaderConfig.Load();
        }
        catch (Exception e)
        {
            Log.Error(e, "load downloader.json");
            MessageBox.Show(
                $"downloader.json could not be loaded, so there is nothing to download.\n\n{e.Message}",
                "ModMii", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        var window = new MainWindow(config);
        MainWindow = window;
        window.Show();
    }
}
