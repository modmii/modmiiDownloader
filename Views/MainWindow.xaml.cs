// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Views;

using ModMiiDownloader.Controls;
using ModMiiDownloader.Model;
using ModMiiDownloader.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

public partial class MainWindow : Window
{
    private const string UnknownD2xRev = "korboscrewedup";

    private readonly Dictionary<string, DownloadListSectionControl> _sections = new(StringComparer.Ordinal);
    private readonly DownloaderConfig _config;
    private readonly string? _d2xRev;

    private bool _enterD2xSettings;
    private bool _restoring;

    public MainWindow(DownloaderConfig config)
    {
        _config = config;
        InitializeComponent();
        ApplyTabIcons();

        string? queue = QueueVars.Read(config.Paths.TempCheck);
        if (queue is not null)
        {
            Dictionary<string, string> vars = QueueVars.Parse(queue);
            _d2xRev = vars.TryGetValue("d2x-beta-rev", out string? rev) && rev != "" ? rev : UnknownD2xRev;
        }

        RegisterSections();
        ThemesGrid.Initialize(config);
        D2xGrid.Initialize(config);

        LoadContent();
        WireEvents();

        if (queue is not null)
            RestoreQueue(queue);

        D2xGrid.ApplyIcons();
        UpdateStatus();
    }

    private const int TabIconSize = 20;

    private void ApplyTabIcons()
    {
        for (int i = 0; i < Tabs.Items.Count; i++)
        {
            if (Tabs.Items[i] is not TabItem tab || tab.Header is not string text)
                continue;

            var panel = new StackPanel { Orientation = Orientation.Horizontal };
            panel.Children.Add(new Image
            {
                Source = Icons.Get((i + 1).ToString(), TabIconSize),
                Width = TabIconSize,
                Height = TabIconSize,
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center,
            });
            panel.Children.Add(new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center });

            tab.Header = panel;
            tab.Padding = new Thickness(10, 4, 10, 4);
        }
    }

    public DownloaderConfig Config => _config;

    public string? D2xRev => _d2xRev;

    public D2xCheckGridControl D2x => D2xGrid;
    public WaninCheckGridControl Wanin => WaninGrid;
    public ThemeGridControl Themes => ThemesGrid;

    public IReadOnlyDictionary<string, DownloadListSectionControl> SectionsByCategory => _sections;

    private void RegisterSections()
    {
        foreach (DownloadListSectionControl section in new[] {
            SecSysMenus, SecRealSigned, SecFakeSigned, SecContent, SecChannels, SecOtherWads,
            SecExploits, SecWiiHomebrew, SecBothHomebrew, SecHbc, SecvWiiHomebrew,
            SecHermes, SecCmios, SecPc, SecWiiUHomebrew,
        })
        {
            _sections[section.Category] = section;
        }
    }

    private void LoadContent()
    {
        foreach (DownloadListSectionControl section in _sections.Values)
            section.Load(_config);

        D2xGrid.Setup(CiosMapSet.Load(_config.Paths, _d2xRev));
    }

    private void WireEvents()
    {
        foreach (DownloadListSectionControl section in _sections.Values)
            WireSelectionNotifications(section);

        D2xGrid.SelectionChanged += OnCheckedChanged;
        WaninGrid.SelectionChanged += OnCheckedChanged;
        ThemesGrid.SelectionChanged += OnCheckedChanged;
    }

    private void WireSelectionNotifications(DownloadListSectionControl section)
    {
        foreach (DownloadEntry entry in section.List.Entries)
            entry.PropertyChanged += OnEntryPropertyChanged;

        section.List.Entries.CollectionChanged += (_, e) =>
        {
            if (e.NewItems is not null)
                foreach (DownloadEntry entry in e.NewItems)
                    entry.PropertyChanged += OnEntryPropertyChanged;

            UpdateStatus();
        };
    }

    private void OnEntryPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DownloadEntry.IsSelected))
            UpdateStatus();
    }

    private void OnCheckedChanged(object? sender, EventArgs e)
    {
        UpdateStatus();
    }

    private void OnD2xSettingsClick(object sender, RoutedEventArgs e)
    {
        _enterD2xSettings = true;
        Close();
    }

    private void OnWiiRecommendedClick(object sender, RoutedEventArgs e)
    {
        D2xGrid.SelectWiiRecommended();
    }

    private void OnvWiiRecommendedClick(object sender, RoutedEventArgs e)
    {
        D2xGrid.SelectvWiiRecommended();
    }

    private void OnDownloadClick(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OnSearchClick(object sender, RoutedEventArgs e)
    {
        var dialog = new SearchWindow(this) { Owner = this };
        dialog.ShowDialog();

        UpdateStatus();
    }

    private void OnStatusBarClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        OnSearchClick(sender, e);
    }

    public string MakeQueue()
    {
        var builder = new StringBuilder();

        foreach (DownloadListSectionControl section in _sections.Values)
            builder.Append(section.GetSelected());

        builder.Append(WaninGrid.GetSelected());
        builder.Append(D2xGrid.GetSelected());
        builder.Append(ThemesGrid.GetSelected());
        builder.Append(QueueVars.Line("effect", (ChannelEffectCombo.SelectedItem as ComboBoxItem)?.Content as string ?? ""));
        builder.Append(QueueVars.Line("nextpage", (Tabs.SelectedIndex + 1).ToString()));

        return builder.ToString();
    }

    private void RestoreQueue(string queue)
    {
        _restoring = true;
        try
        {
            Dictionary<string, string> vars = QueueVars.Parse(queue);

            if (vars.TryGetValue("effect", out string? effect) && effect != "")
            {
                for (int i = 0; i < ChannelEffectCombo.Items.Count; i++)
                {
                    if (((ChannelEffectCombo.Items[i] as ComboBoxItem)?.Content as string) != effect)
                        continue;
                    ChannelEffectCombo.SelectedIndex = i;
                    break;
                }
            }

            if (vars.TryGetValue("nextpage", out string? nextPage) &&
                int.TryParse(nextPage, out int page) &&
                page >= 1 && page <= Tabs.Items.Count)
            {
                Tabs.SelectedIndex = page - 1;
            }

            IEnumerable<string> queued = vars
                .Where(pair => pair.Value == "*" || pair.Key is "No-Spin" or "Spin" or "Fast-Spin")
                .Select(pair => pair.Key);

            foreach (string key in queued)
            {
                foreach (DownloadListSectionControl section in _sections.Values)
                    section.SelectChild(key);

                WaninGrid.SelectChild(key);
                D2xGrid.SelectChild(key);
                ThemesGrid.SelectChild(key);
            }
        }
        finally
        {
            _restoring = false;
        }
    }

    private void SaveQueue()
    {
        string queue = MakeQueue();
        if (_enterD2xSettings)
            queue += QueueVars.Line("nextgoto", "betaswitch");

        if (!QueueVars.Write(_config.Paths.TempCheck, queue))
            Log.Write("Could not write the queue to any of the configured locations.");
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        SaveQueue();
        base.OnClosing(e);
    }

    public void UpdateStatus()
    {
        if (_restoring)
            return;

        int count = CountQueued();
        string text = count switch
        {
            0 => "No items",
            1 => "1 item",
            _ => $"{count} items",
        };

        StatusLabel.Text = $"{text} in queue";
    }

    private int CountQueued()
    {
        int count = _sections.Values.Sum(section => section.List.SelectedCount);
        count += D2xGrid.CheckedCount;
        count += WaninGrid.CheckedCount;
        count += ThemesGrid.CheckedCount;
        return count;
    }
}
