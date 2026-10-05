// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader;

using ModMiiDownloader.Forms;
using ModMiiDownloader.Model;

internal static class Program {
    [STAThread]
    private static int Main() {
        try {
            return Run();
        } catch (Exception e) {
            Log.Error(e, "start the downloader");
            MessageBox.Show(
                $"The downloader could not start.\n\n{e.GetType().Name}: {e.Message}",
                "ModMii", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }

    private static int Run() {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        DownloaderConfig config;
        try {
            config = DownloaderConfig.Load();
        } catch (Exception e) {
            Log.Error(e, "load downloader.json");
            MessageBox.Show(
                $"downloader.json could not be loaded, so there is nothing to download.\n\n{e.Message}",
                "ModMii", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }

        using var form = new MainForm(config);
        Application.Run(form);
        return 0;
    }
}
