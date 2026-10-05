// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Views;

using ModMiiDownloader.Controls;
using ModMiiDownloader.Model;
using ModMiiDownloader.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

public partial class SearchWindow : Window
{
    private static readonly Regex CiosName = new(@"^c(\d+)_(\d+)_", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly MainWindow _main;
    private readonly DownloaderConfig _config;
    private readonly HashSet<string> _originalIds = [];

    public SearchWindow(MainWindow main)
    {
        _main = main;
        _config = main.Config;

        InitializeComponent();

        QueryTextBox.Focus();

        SecResultsList.EntryDoubleClicked += OnResultDoubleClicked;
        SecQueueList.EntryDoubleClicked += OnQueueDoubleClicked;

        PopulateQueue();
    }

    private IEnumerable<DownloadEntry> QueueEntries => SecQueueList.Entries;

    private HashSet<string> QueueIds => QueueEntries.Select(entry => entry.Id).ToHashSet(StringComparer.Ordinal);

    private IEnumerable<(string Name, CheckBox Box)> AllCheckBoxes =>
        _main.D2x.Boxes.Concat(_main.Wanin.Boxes).Concat(_main.Themes.Boxes).Select(pair => (pair.Key, pair.Value));

    private void PopulateQueue()
    {
        foreach (DownloadListSectionControl section in _main.SectionsByCategory.Values)
        {
            foreach (DownloadEntry entry in section.SelectedEntries)
                SecQueueList.Add(Clone(entry));
        }

        foreach ((string name, CheckBox box) in AllCheckBoxes.Where(pair => pair.Box.IsEnabled && pair.Box.IsChecked == true))
        {
            DownloadEntry? entry = CheckBoxEntry(name);
            if (entry is not null)
                SecQueueList.Add(entry);
        }

        Sort(SecQueueList);

        foreach (string id in QueueIds)
            _originalIds.Add(id);
    }

    private static DownloadEntry Clone(DownloadEntry entry)
    {
        DownloadEntry clone = entry.Info is not null
            ? new DownloadEntry(entry.Info, entry.Page ?? "", entry.Category ?? "")
            : new DownloadEntry(entry.Id, entry.Name, entry.IconKey);
        clone.Visited = entry.Visited;
        return clone;
    }

    private DownloadEntry? CheckBoxEntry(string name)
    {
        string? display = _config.CheckboxDisplayName(name);
        if (display is null)
            return null;

        if (display.Contains("PLACEHOLDER") && _main.D2xRev is not null)
            display = display.Replace("PLACEHOLDER", $"d2x-v{_main.D2xRev}");

        return new DownloadEntry(name, display, CheckBoxIcon(name));
    }

    private string CheckBoxIcon(string name)
    {
        Match match = CiosName.Match(name);
        return !match.Success
            ? Icons.Blank
            : _config.IsRecommendedWiiCios(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value))
            ? "recommended"
            : Icons.Blank;
    }

    private static void Sort(DownloadListControl list)
    {
        List<DownloadEntry> sorted = [.. list.Entries.OrderBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase)];
        list.Entries.Clear();
        foreach (DownloadEntry entry in sorted)
            list.Entries.Add(entry);
    }

    private void OnQueryChanged(object sender, TextChangedEventArgs e)
    {
        RunSearch(QueryTextBox.Text);
    }

    private void RunSearch(string query)
    {
        string clean = Sanitize(query);
        SecResultsList.Entries.Clear();

        if (clean.Length == 0)
            return;

        HashSet<string> queued = QueueIds;
        var matches = new List<DownloadEntry>();

        foreach (KeyValuePair<string, Dictionary<string, DownloadCategory>> pageEntry in _config.DownloadList)
        {
            string page = pageEntry.Key;
            foreach (KeyValuePair<string, DownloadCategory> categoryEntry in pageEntry.Value)
            {
                string category = categoryEntry.Key;
                matches.AddRange(_config.Items(page, category)
                    .Where(info => !queued.Contains(info.Id) && !info.HiddenHere)
                    .Select(info => new DownloadEntry(info, page, category))
                    .Where(entry => entry.Matches(clean)));
            }
        }

        matches.AddRange(MatchingCheckBoxes(clean, queued));
        matches.Sort((left, right) => string.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase));

        foreach (DownloadEntry entry in matches)
            SecResultsList.Add(entry);

        if (matches.Count == 0)
            SecResultsList.Add(DownloadEntry.Placeholder($"No results for \"{query}\""));
    }

    private IEnumerable<DownloadEntry> MatchingCheckBoxes(string clean, HashSet<string> queued)
    {
        foreach ((string name, CheckBox box) in AllCheckBoxes)
        {
            if (!box.IsEnabled || queued.Contains(name))
                continue;

            string? display = _config.CheckboxDisplayName(name);
            if (display is null)
                continue;

            if (!Sanitize(display).Contains(clean) && !Sanitize(name).Contains(clean))
                continue;

            DownloadEntry? entry = CheckBoxEntry(name);
            if (entry is not null)
                yield return entry;
        }
    }

    private static string Sanitize(string text)
    {
        return Search.Sanitize(text);
    }

    private void RefreshResults()
    {
        SecResultsList.DeselectAll();
        RunSearch(QueryTextBox.Text);
    }

    private void OnResultDoubleClicked(object? sender, DownloadEntry entry)
    {
        AddToQueue(entry);
        Dispatcher.BeginInvoke(RefreshResults);
    }

    private void OnQueueDoubleClicked(object? sender, DownloadEntry entry)
    {
        RemoveFromQueue(entry);
        Dispatcher.BeginInvoke(RefreshResults);
    }

    private void OnAddClick(object sender, RoutedEventArgs e)
    {
        foreach (DownloadEntry entry in SecResultsList.SelectedEntries.ToList())
            AddToQueue(entry);
        RefreshResults();
    }

    private void OnRemoveClick(object sender, RoutedEventArgs e)
    {
        foreach (DownloadEntry entry in SecQueueList.SelectedEntries.ToList())
            RemoveFromQueue(entry);
        RefreshResults();
    }

    private void OnDoneClick(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void AddToQueue(DownloadEntry entry)
    {
        if (entry.Disabled || QueueIds.Contains(entry.Id))
            return;

        entry.IsSelected = false;
        SecQueueList.Add(entry);
        Sort(SecQueueList);
    }

    private void RemoveFromQueue(DownloadEntry entry)
    {
        DownloadEntry? item = SecQueueList.Find(entry.Id);
        if (item is not null)
            SecQueueList.Entries.Remove(item);
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        HashSet<string> current = QueueIds;
        if (current.SetEquals(_originalIds))
        {
            base.OnClosing(e);
            return;
        }

        MessageBoxResult result = Confirm(current);
        switch (result)
        {
            case MessageBoxResult.Yes:
                Apply();
                break;
            case MessageBoxResult.Cancel:
                e.Cancel = true;
                return;
        }

        base.OnClosing(e);
    }

    private MessageBoxResult Confirm(HashSet<string> current)
    {
        int added = current.Except(_originalIds).Count();
        int removed = _originalIds.Except(current).Count();

        var details = new List<string>();
        if (added > 0)
            details.Add($"{added} new item{(added > 1 ? "s" : "")}");
        if (removed > 0)
            details.Add($"{removed} removed item{(removed > 1 ? "s" : "")}");

        string text = "Do you want to save your changes?";
        if (details.Count > 0)
            text += $"\n\n{string.Join("\n", details)}";

        return MessageBox.Show(this, text, "Search", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
    }

    private void Apply()
    {
        foreach (DownloadListSectionControl section in _main.SectionsByCategory.Values)
            section.DeselectAll();
        CheckBoxTools.UncheckAll(_main.D2x.Boxes);
        CheckBoxTools.UncheckAll(_main.Wanin.Boxes);
        CheckBoxTools.UncheckAll(_main.Themes.Boxes);

        foreach (DownloadEntry entry in QueueEntries)
        {
            if (entry.IsCheckBox)
            {
                _main.D2x.SelectChild(entry.Id);
                _main.Wanin.SelectChild(entry.Id);
                _main.Themes.SelectChild(entry.Id);
                continue;
            }

            if (entry.Category is not null &&
                _main.SectionsByCategory.TryGetValue(entry.Category, out DownloadListSectionControl? section))
            {
                section.SelectChild(entry.Id);
            }
        }
    }
}
