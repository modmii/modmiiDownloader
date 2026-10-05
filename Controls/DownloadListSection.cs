// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Model;
using System.ComponentModel;
using System.Text;

public class DownloadListSection : GroupBox {
    private IReadOnlyList<string> _hidden = [];

    public DownloadListSection() {
        List = new DownloadListView { Dock = DockStyle.Fill };
        List.EntryClicked += OnEntryClicked;

        ToggleButton = new Button {
            Text = "Toggle All",
            Dock = DockStyle.Bottom,
            Height = 26,
            FlatStyle = FlatStyle.System,
        };
        ToggleButton.Click += OnToggleClick;

        Controls.Add(List);
        Controls.Add(ToggleButton);
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DownloadListView List { get; }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Button ToggleButton { get; }

    [Category("Data")]
    [DefaultValue("")]
    public string Page { get; set; } = "";

    [Category("Data")]
    [DefaultValue("")]
    public string Category { get; set; } = "";

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IEnumerable<DownloadEntry> SelectedEntries => List.SelectedEntries;

    public void Load(DownloaderConfig config) {
        IReadOnlyList<DownloadItemInfo> items = config.Items(Page, Category);

        List.SetEntries(items
            .Where(info => !info.HiddenHere)
            .Select(info => new DownloadEntry(info, Page, Category)));

        _hidden = [.. items.Where(info => info.HiddenHere && !info.Disabled).Select(info => info.Id)];
    }

    public void HideToggle() {
        Controls.Remove(ToggleButton);
    }

    public void SelectChild(string id) {
        List.Select(id);
    }

    public void DeselectAll() {
        List.DeselectAll();
    }

    public string GetSelected() {
        var builder = new StringBuilder();

        foreach (ListViewItem item in List.Items) {
            var entry = (DownloadEntry)item.Tag!;
            if (entry.Disabled) continue;
            builder.Append(QueueVars.Line(entry.Id, item.Selected));
        }

        foreach (string id in _hidden) builder.Append(QueueVars.Line(id, selected: false));

        return builder.ToString();
    }

    private void OnToggleClick(object? sender, EventArgs e) {
        List.ToggleAll();
    }

    private void OnEntryClicked(object? sender, DownloadEntryEventArgs e) {
        if (e.Entry.Url is not null) {
            e.Entry.Visited = true;
            List.Invalidate(e.Item.Bounds);
            OpenUrl(e.Entry.Url);
        }

        if (e.Entry.Warning is not null && e.Item.Selected) {
            DialogResult answer = MessageBox.Show(
                this, e.Entry.Warning, "Warning",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) e.Item.Selected = false;
        }
    }

    public static void OpenUrl(string url) {
        try {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        } catch (Exception e) {
            Log.Error(e, $"open \"{url}\"");
        }
    }
}
