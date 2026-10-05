// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

public partial class DownloadListSectionControl : UserControl
{
    private IReadOnlyList<string> _hidden = [];

    public DownloadListSectionControl()
    {
        InitializeComponent();
        List.EntryClicked += OnEntryClicked;
    }

    public string Title
    {
        get => Group.Header as string ?? "";
        set => Group.Header = value;
    }

    public string Page { get; set; } = "";
    public string Category { get; set; } = "";

    public IEnumerable<DownloadEntry> SelectedEntries => List.SelectedEntries;

    public void Load(DownloaderConfig config)
    {
        IReadOnlyList<DownloadItemInfo> items = config.Items(Page, Category);

        List.SetEntries(items
            .Where(info => !info.HiddenHere)
            .Select(info => new DownloadEntry(info, Page, Category)));

        _hidden = [.. items.Where(info => info.HiddenHere && !info.Disabled).Select(info => info.Id)];
    }

    public void SelectChild(string id)
    {
        List.Select(id);
    }

    public void DeselectAll()
    {
        List.DeselectAll();
    }

    public string GetSelected()
    {
        var builder = new StringBuilder();

        foreach (DownloadEntry entry in List.Entries)
        {
            if (entry.Disabled)
                continue;
            builder.Append(QueueVars.Line(entry.Id, entry.IsSelected));
        }

        foreach (string id in _hidden)
            builder.Append(QueueVars.Line(id, selected: false));

        return builder.ToString();
    }

    private void OnToggleAllClick(object sender, RoutedEventArgs e)
    {
        List.ToggleAll();
    }

    private void OnEntryClicked(object? sender, DownloadEntry entry)
    {
        if (entry.Url is not null)
        {
            entry.Visited = true;
            OpenUrl(entry.Url);
        }

        if (entry.Warning is not null && entry.IsSelected)
        {
            MessageBoxResult answer = MessageBox.Show(
                Window.GetWindow(this), entry.Warning, "Warning",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (answer != MessageBoxResult.Yes)
                entry.IsSelected = false;
        }
    }

    public static void OpenUrl(string url)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception e)
        {
            Log.Error(e, $"open \"{url}\"");
        }
    }
}
