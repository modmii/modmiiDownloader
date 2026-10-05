// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

public partial class WaninCheckGridControl : UserControl
{
    private const int RowHeight = 20;
    private const int CheckBoxHeight = 18;
    private const int LabelWidth = 92;
    private const int SlotWidth = 50;

    private static readonly (string Label, string Suffix)[] Rows =
    [
        ("Wanin-v21 [37]", "37_v21"),
        ("Wanin-v21 [38]", "38_v21"),
        ("Wanin-v21 [53]", "53_v21"),
        ("Wanin-v21 [55]", "55_v21"),
        ("Wanin-v21 [56]", "56_v21"),
        ("Wanin-v21 [57]", "57_v21"),
        ("Wanin-v21 [58]", "58_v21"),
        ("Wanin-v20 [38]", "38_v20"),
        ("Wanin-v20 [56]", "56_v20"),
        ("Wanin-v20 [57]", "57_v20"),
        ("Wanin-v19 [37]", "37_v19"),
        ("Wanin-v19 [38]", "38_v19"),
        ("Wanin-v19 [57]", "57_v19"),
        ("Wanin-v17b [38]", "v17b"),
        ("Wanin-v14 [38]", "v14"),
    ];

    private readonly Dictionary<string, CheckBox> _boxes = [];

    public event EventHandler? SelectionChanged;

    public IReadOnlyDictionary<string, CheckBox> Boxes => _boxes;

    public int CheckedCount => _boxes.Values.Count(box => box.IsEnabled && box.IsChecked == true);

    public WaninCheckGridControl()
    {
        InitializeComponent();

        for (int row = 0; row < Rows.Length; row++)
        {
            (string label, string suffix) = Rows[row];
            int top = row * RowHeight;

            TextBlock caption = GridFactory.RowLabel(label);
            Canvas.SetLeft(caption, 0);
            Canvas.SetTop(caption, top);
            caption.Width = LabelWidth;
            caption.Height = RowHeight - 2;
            Host.Children.Add(caption);

            CheckBox first = GridFactory.Box($"c249_{suffix}", "249", out _);
            first.Checked += OnBoxCheckedChanged;
            first.Unchecked += OnBoxCheckedChanged;
            Canvas.SetLeft(first, LabelWidth + 2);
            Canvas.SetTop(first, top);
            first.Width = SlotWidth;
            first.Height = CheckBoxHeight;
            Host.Children.Add(first);
            _boxes[$"c249_{suffix}"] = first;

            CheckBox second = GridFactory.Box($"c250_{suffix}", "250", out _);
            second.Checked += OnBoxCheckedChanged;
            second.Unchecked += OnBoxCheckedChanged;
            Canvas.SetLeft(second, LabelWidth + SlotWidth + 4);
            Canvas.SetTop(second, top);
            second.Width = SlotWidth;
            second.Height = CheckBoxHeight;
            Host.Children.Add(second);
            _boxes[$"c250_{suffix}"] = second;
        }

        Host.Width = LabelWidth + (2 * SlotWidth) + 4;
        Host.Height = Rows.Length * RowHeight;
    }

    public string GetSelected()
    {
        return CheckBoxTools.GetSelected(_boxes);
    }

    public void SelectChild(string name)
    {
        CheckBoxTools.SelectChild(_boxes, name);
    }

    private void OnBoxCheckedChanged(object sender, RoutedEventArgs e)
    {
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnToggleClick(object sender, RoutedEventArgs e)
    {
        CheckBoxTools.Toggle(_boxes.Values);
    }
}
