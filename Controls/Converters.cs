// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Resources;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

public sealed class IconKeyToImageConverter : IValueConverter
{
    public int Size { get; set; } = 16;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string key = value as string ?? Resources.Icons.Blank;
        return Icons.Get(key, Size);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

public sealed class RowBackgroundConverter : IMultiValueConverter
{
    private static readonly SolidColorBrush AlternateBrush = MakeAlternateBrush();

    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        bool selected = values.Length > 0 && values[0] is true;
        int index = values.Length > 1 && values[1] is int i ? i : 0;

        if (selected)
            return SystemColors.HighlightBrush;
        return index % 2 == 1 ? AlternateBrush : Brushes.Transparent;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }

    private static SolidColorBrush MakeAlternateBrush()
    {
        Color window = SystemColors.WindowColor;
        Color control = SystemColors.ControlColor;
        var color = Color.FromRgb(
            (byte)(((window.R * 12) + (control.R * 4)) / 16),
            (byte)(((window.G * 12) + (control.G * 4)) / 16),
            (byte)(((window.B * 12) + (control.B * 4)) / 16));
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}

public sealed class RowForegroundConverter : IMultiValueConverter
{
    private static readonly SolidColorBrush VisitedLinkBrush = MakeFrozen(Color.FromRgb(128, 0, 128));

    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        bool disabled = values.Length > 0 && values[0] is true;
        bool selected = values.Length > 1 && values[1] is true;
        bool isLink = values.Length > 2 && values[2] is true;
        bool visited = values.Length > 3 && values[3] is true;

        if (disabled)
            return SystemColors.GrayTextBrush;
        if (selected)
            return SystemColors.HighlightTextBrush;
        if (isLink)
            return visited ? VisitedLinkBrush : SystemColors.HotTrackBrush;
        return SystemColors.ControlTextBrush;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }

    private static SolidColorBrush MakeFrozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
