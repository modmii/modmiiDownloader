// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Model;
using ModMiiDownloader.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

public partial class D2xCheckGridControl : UserControl
{
    private const int RowHeight = 20;
    private const int LabelWidth = 34;
    private const int WiiSlotWidth = 62;

    private static readonly (int Base, int[] Slots)[] WiiRows =
    [
        (37, [249, 250]),
        (38, [249, 250, 248]),
        (53, [249, 250]),
        (55, [249, 250]),
        (56, [249, 250]),
        (57, [249, 250]),
        (58, [249, 250, 251]),
        (60, [249, 250]),
        (70, [249, 250]),
        (80, [249, 250]),
    ];

    private static readonly (int Base, int Slot)[] vWiiRows =
    [
        (38, 248),
        (56, 249),
        (57, 250),
        (58, 251),
    ];

    private readonly Dictionary<string, CheckBox> _boxes = [];
    private readonly Dictionary<string, TextBlock> _labels = [];
    private readonly List<Image> _hearts = [];

    private DownloaderConfig? _config;
    private bool _wiiReady;
    private bool _vWiiReady;

    public D2xCheckGridControl()
    {
        InitializeComponent();
        BuildWiiRows();
        BuildvWiiRows();
    }

    public event EventHandler? SelectionChanged;

    public IReadOnlyDictionary<string, CheckBox> Boxes => _boxes;

    public int CheckedCount => _boxes.Values.Count(box => box.IsEnabled && box.IsChecked == true);

    public void Initialize(DownloaderConfig config)
    {
        _config = config;
        _hearts.Clear();

        foreach ((int baseIos, int[] slots) in WiiRows)
        {
            foreach (int slot in slots)
            {
                if (!config.IsRecommendedWiiCios(slot, baseIos))
                    continue;
                RegisterHeart($"cIOS{slot}[{baseIos}]-d2x-v10-beta52");
            }
        }

        foreach ((int baseIos, int slot) in vWiiRows)
            RegisterHeart($"cIOS{slot}[{baseIos}]-d2x-vWii");
    }

    private void RegisterHeart(string name)
    {
        if (_boxes.TryGetValue(name, out CheckBox? box) && box.Content is TextBlock label &&
            label.Inlines.FirstInline is InlineUIContainer { Child: Image icon })
        {
            _hearts.Add(icon);
        }
    }

    public void ApplyIcons()
    {
        foreach (Image icon in _hearts)
        {
            icon.Source = Icons.Get("recommended", GridFactory.HeartIconSize);
            icon.Visibility = Visibility.Visible;
        }
    }

    public void Setup(CiosMapSet maps)
    {
        if (maps.Wii is not null)
        {
            Group.Header = $"{maps.Wii.Name} cIOS";
            _wiiReady = true;

            foreach ((int baseIos, int[] _) in WiiRows)
                SetBaseEnabled($"b{baseIos}", $"{baseIos}\\]-d2x-v10-beta52$", maps.Wii.HasBase(baseIos));
        }

        if (maps.vWii is not null)
        {
            _vWiiReady = true;
            foreach ((int baseIos, int _) in vWiiRows)
                SetBaseEnabled($"bv{baseIos}", $"{baseIos}\\]-d2x-vWii$", maps.vWii.HasBase(baseIos));
        }

        UpdateToggleButtonEnabled();
    }

    private void UpdateToggleButtonEnabled()
    {
        ToggleButton.IsEnabled = Tabs.SelectedIndex == 0 ? _wiiReady : _vWiiReady;
    }

    private void OnTabsSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateToggleButtonEnabled();
    }

    public void SelectWiiRecommended()
    {
        Tabs.SelectedIndex = 0;

        if (_config is null)
            return;

        CheckBoxTools.Check([.. _config.RecommendedWiiCios
            .Select(cios => _boxes.TryGetValue($"cIOS{cios.Slot}[{cios.Base}]-d2x-v10-beta52", out CheckBox? box) ? box : null)
            .OfType<CheckBox>()]);
    }

    public void SelectvWiiRecommended()
    {
        Tabs.SelectedIndex = 1;
        CheckBoxTools.CheckMatching(_boxes, "-vWii$");
    }

    public string GetSelected()
    {
        return CheckBoxTools.GetSelected(_boxes);
    }

    public void SelectChild(string name)
    {
        CheckBoxTools.SelectChild(_boxes, name);
    }

    private void SetBaseEnabled(string labelName, string boxPattern, bool enabled)
    {
        if (_labels.TryGetValue(labelName, out TextBlock? label))
            label.IsEnabled = enabled;

        foreach (CheckBox box in CheckBoxTools.Matching(_boxes, boxPattern))
            box.IsEnabled = enabled;
    }

    private void BuildWiiRows()
    {
        for (int row = 0; row < WiiRows.Length; row++)
        {
            (int baseIos, int[] slots) = WiiRows[row];
            int top = row * RowHeight;

            TextBlock caption = GridFactory.RowLabel($"[{baseIos}]", enabled: false);
            Canvas.SetLeft(caption, 0);
            Canvas.SetTop(caption, top);
            caption.Width = LabelWidth;
            caption.Height = RowHeight - 2;
            WiiCanvas.Children.Add(caption);
            _labels[$"b{baseIos}"] = caption;

            for (int i = 0; i < slots.Length; i++)
            {
                CheckBox box = GridFactory.Box($"cIOS{slots[i]}[{baseIos}]-d2x-v10-beta52", slots[i].ToString(), out _, enabled: false, withHeart: true);
                box.Checked += OnBoxCheckedChanged;
                box.Unchecked += OnBoxCheckedChanged;
                Canvas.SetLeft(box, LabelWidth + (i * WiiSlotWidth));
                Canvas.SetTop(box, top);
                box.Width = WiiSlotWidth;
                box.Height = RowHeight - 2;
                WiiCanvas.Children.Add(box);
                _boxes[$"cIOS{slots[i]}[{baseIos}]-d2x-v10-beta52"] = box;
            }
        }

        WiiCanvas.Width = LabelWidth + (3 * WiiSlotWidth);
        WiiCanvas.Height = WiiRows.Length * RowHeight;
    }

    private void BuildvWiiRows()
    {
        for (int row = 0; row < vWiiRows.Length; row++)
        {
            (int baseIos, int slot) = vWiiRows[row];
            int top = row * RowHeight;

            TextBlock caption = GridFactory.RowLabel($"[{baseIos}]", enabled: false);
            Canvas.SetLeft(caption, 0);
            Canvas.SetTop(caption, top);
            caption.Width = LabelWidth;
            caption.Height = RowHeight - 2;
            vWiiCanvas.Children.Add(caption);
            _labels[$"bv{baseIos}"] = caption;

            CheckBox box = GridFactory.Box($"cIOS{slot}[{baseIos}]-d2x-vWii", slot.ToString(), out _, enabled: false, withHeart: true);
            box.Checked += OnBoxCheckedChanged;
            box.Unchecked += OnBoxCheckedChanged;
            Canvas.SetLeft(box, LabelWidth + (SlotColumn(slot) * WiiSlotWidth));
            Canvas.SetTop(box, top);
            box.Width = WiiSlotWidth;
            box.Height = RowHeight - 2;
            vWiiCanvas.Children.Add(box);
            _boxes[$"cIOS{slot}[{baseIos}]-d2x-vWii"] = box;
        }

        vWiiCanvas.Width = LabelWidth + (3 * WiiSlotWidth);
        vWiiCanvas.Height = vWiiRows.Length * RowHeight;
    }

    private static int SlotColumn(int slot)
    {
        foreach ((int _, int[] slots) in WiiRows)
        {
            int index = Array.IndexOf(slots, slot);
            if (index >= 0)
                return index;
        }

        return 0;
    }

    private void OnBoxCheckedChanged(object sender, RoutedEventArgs e)
    {
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnToggleClick(object sender, RoutedEventArgs e)
    {
        string pattern = Tabs.SelectedIndex == 0 ? @"cIOS\d+\[\d+\]-d2x-v10-beta52$" : "-vWii$";
        CheckBoxTools.ToggleMatching(_boxes, pattern);
    }
}
