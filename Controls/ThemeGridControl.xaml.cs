// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

public partial class ThemeGridControl : UserControl
{
    private const string ThemesUrl = "https://modmii.github.io/WiiThemes.html";
    private const string StockTheme = "Original";

    private const int LabelWidth = 81;
    private const int HeaderHeight = 53;
    private const double CheckBoxSize = 15;

    private static readonly (string Caption, string Key, bool HasWads)[] Rows =
    [
        ("4.3U", "4.3U", true),
        ("4.2U", "4.2U", true),
        ("4.1U", "4.1U", true),
        ("4.3E", "4.3E", true),
        ("4.2E", "4.2E", true),
        ("4.1E", "4.1E", true),
        ("4.3J", "4.3J", true),
        ("4.2J", "4.2J", true),
        ("4.1J", "4.1J", true),
        ("4.3K", "4.3K", true),
        ("4.2K", "4.2K", true),
        ("4.1K", "4.1K", true),
        ("vWii U", "vWiiU", false),
        ("vWii E", "vWiiE", false),
        ("vWii J", "vWiiJ", false),
    ];

    private readonly List<Column> _columns = [];
    private readonly Dictionary<string, CheckBox> _boxes = [];

    private Button? _youtube;
    private readonly List<(Button Button, string Pattern)> _columnHeaders = [];
    private readonly List<(Button Button, string Key)> _rowHeaders = [];
    private readonly List<CheckBox> _cells = [];

    public ThemeGridControl()
    {
        InitializeComponent();
    }

    public event EventHandler? SelectionChanged;

    public IReadOnlyDictionary<string, CheckBox> Boxes => _boxes;

    public int CheckedCount => _boxes.Values.Count(box => box.IsChecked == true);

    public void Initialize(DownloaderConfig config)
    {
        Build(config.Themes);
    }

    public string GetSelected()
    {
        return CheckBoxTools.GetSelected(_boxes);
    }

    public void SelectChild(string name)
    {
        CheckBoxTools.SelectChild(_boxes, name);
    }

    private void Build(IEnumerable<string> themes)
    {
        Surface.Children.Clear();
        _columns.Clear();
        _boxes.Clear();
        _columnHeaders.Clear();
        _rowHeaders.Clear();
        _cells.Clear();
        BuildColumns(themes);

        if (_columns.Count == 0)
            return;

        _youtube = HeaderButton("Youtube\nPreview");
        _youtube.Click += (_, _) => DownloadListSectionControl.OpenUrl(ThemesUrl);
        Surface.Children.Add(_youtube);

        for (int column = 0; column < _columns.Count; column++)
        {
            string pattern = _columns[column].TogglePattern;
            Button header = HeaderButton(_columns[column].Caption);
            header.Click += (_, _) => CheckBoxTools.ToggleMatching(_boxes, pattern);
            Surface.Children.Add(header);
            _columnHeaders.Add((header, pattern));
        }

        for (int row = 0; row < Rows.Length; row++)
        {
            (string caption, string key, bool hasWads) = Rows[row];

            Button rowButton = HeaderButton(caption);
            rowButton.Click += (_, _) => CheckBoxTools.ToggleMatching(_boxes, key);
            Surface.Children.Add(rowButton);
            _rowHeaders.Add((rowButton, key));

            for (int column = 0; column < _columns.Count; column++)
            {
                if (_columns[column].IsWad && !hasWads)
                    continue;

                string name = _columns[column].VariableFor(key);
                CheckBox box = ThemeBox();
                box.Checked += OnBoxCheckedChanged;
                box.Unchecked += OnBoxCheckedChanged;
                Surface.Children.Add(box);
                _boxes[name] = box;
                _cells.Add(box);
            }
        }

        Reflow();
    }

    private void OnBoxCheckedChanged(object sender, RoutedEventArgs e)
    {
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnSurfaceSizeChanged(object sender, SizeChangedEventArgs e)
    {
        Reflow();
    }

    private void Reflow()
    {
        if (_columns.Count == 0 || Surface.ActualWidth <= 0 || Surface.ActualHeight <= 0)
            return;

        DpiScale dpi = VisualTreeHelper.GetDpi(this);
        double sx = dpi.DpiScaleX;
        double sy = dpi.DpiScaleY;

        double cellWidth = Math.Max(1, (Surface.ActualWidth - LabelWidth) / _columns.Count);
        double rowHeight = Math.Max(1, (Surface.ActualHeight - HeaderHeight) / Rows.Length);

        double insetX = Snap(1, sx);
        double insetY = Snap(1, sy);

        double[] columnEdges = new double[_columns.Count + 1];
        for (int column = 0; column < columnEdges.Length; column++)
            columnEdges[column] = Snap(LabelWidth + (column * cellWidth), sx);

        double[] rowEdges = new double[Rows.Length + 1];
        for (int row = 0; row < rowEdges.Length; row++)
            rowEdges[row] = Snap(HeaderHeight + (row * rowHeight), sy);

        double labelEdge = Snap(LabelWidth, sx);
        double headerEdge = rowEdges[0];

        if (_youtube is not null)
            Place(_youtube, insetX, insetY, labelEdge - (2 * insetX), headerEdge - (2 * insetY));

        for (int column = 0; column < _columnHeaders.Count; column++)
            Place(_columnHeaders[column].Button, columnEdges[column] + insetX, insetY,
                columnEdges[column + 1] - columnEdges[column] - (2 * insetX), headerEdge - (2 * insetY));

        int cellIndex = 0;
        for (int row = 0; row < _rowHeaders.Count; row++)
        {
            double top = rowEdges[row];
            double height = rowEdges[row + 1] - top;
            (string _, string key, bool hasWads) = Rows[row];

            Place(_rowHeaders[row].Button, insetX, top + insetY, labelEdge - (2 * insetX), height - (2 * insetY));

            for (int column = 0; column < _columns.Count; column++)
            {
                if (_columns[column].IsWad && !hasWads)
                    continue;

                PlaceCentered(_cells[cellIndex], columnEdges[column], top, columnEdges[column + 1] - columnEdges[column], height, sx, sy);
                cellIndex++;
            }
        }
    }

    private static double Snap(double value, double scale)
    {
        return Math.Round(value * scale, MidpointRounding.AwayFromZero) / scale;
    }

    private static void Place(FrameworkElement element, double left, double top, double width, double height)
    {
        Canvas.SetLeft(element, left);
        Canvas.SetTop(element, top);
        element.Width = width;
        element.Height = height;
    }

    private static void PlaceCentered(FrameworkElement element, double cellLeft, double cellTop, double cellWidth, double cellHeight, double sx, double sy)
    {
        Canvas.SetLeft(element, Snap(cellLeft + ((cellWidth - CheckBoxSize) / 2), sx));
        Canvas.SetTop(element, Snap(cellTop + ((cellHeight - CheckBoxSize) / 2), sy));
        element.Width = CheckBoxSize;
        element.Height = CheckBoxSize;
    }

    private void BuildColumns(IEnumerable<string> themes)
    {
        IList<string> list = themes as IList<string> ?? [.. themes];

        foreach (string theme in list)
            _columns.Add(new Column(theme, IsWad: false));

        foreach (string theme in list.Where(theme => theme != StockTheme))
            _columns.Add(new Column(theme, IsWad: true));
    }

    private sealed record Column(string Theme, bool IsWad)
    {
        public string Caption
        {
            get
            {
                string name = Theme == StockTheme ? Theme : Theme.Split('_').Last();
                return $"{name}\n{(IsWad ? "WAD" : Theme == StockTheme ? "APP" : "CSM")}";
            }
        }

        private string Prefix => Theme == StockTheme ? "O_" : $"{Theme}_";

        public string VariableFor(string row)
        {
            return IsWad ? $"{Prefix}{row}_W" : $"{Prefix}{row}";
        }

        public string TogglePattern => IsWad
            ? $@"{Prefix}.+_W"
            : Theme == StockTheme
                ? "O_"
                : $@"{Prefix}(?!.*_W$).+$";
    }

    private static Button HeaderButton(string caption)
    {
        var text = new TextBlock
        {
            TextAlignment = TextAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
        };

        string[] lines = caption.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            if (i > 0)
                text.Inlines.Add(new LineBreak());
            text.Inlines.Add(new Run(lines[i]));
        }

        return new Button
        {
            Content = text,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
        };
    }

    private static CheckBox ThemeBox()
    {
        var box = new CheckBox
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            UseLayoutRounding = GridFactory.UsesAero2Template,
        };

        GridFactory.ApplyAero2Style(box);
        return box;
    }
}
