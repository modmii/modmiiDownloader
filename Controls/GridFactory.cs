// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

internal static class GridFactory
{
    private static readonly bool UseClassicStyle = IsClassicTheme();
    private static readonly bool UseWindows7Offsets = !UseClassicStyle && Environment.OSVersion.Version < new Version(6, 2);
    internal static readonly bool UsesAero2Template = !UseClassicStyle && Environment.OSVersion.Version >= new Version(6, 2);

    private const double Windows7BoxOffset = 1;
    private const double Windows7TextOffset = -3;

    internal const int HeartIconSize = 16;

    private static bool IsClassicTheme()
    {
        try
        {
            string name = SystemParameters.UxThemeName ?? "";
            string[] wpfThemes = ["Aero", "AeroLite", "Aero2", "Luna", "Royale"];
            return !wpfThemes.Contains(name, StringComparer.OrdinalIgnoreCase);
        }
        catch (Exception)
        {
            return false;
        }
    }

    internal static void ApplyAero2Style(CheckBox box)
    {
        if (UsesAero2Template && Application.Current?.TryFindResource("Aero2CheckBox") is Style style)
            box.Style = style;
    }

    public static CheckBox Box(string name, string text, out Image heartIcon, bool enabled = true, bool withHeart = false)
    {
        heartIcon = new Image
        {
            Width = HeartIconSize,
            Height = HeartIconSize,
            Margin = new Thickness(0, 0, 3, 0),
            Visibility = Visibility.Collapsed,
            UseLayoutRounding = true,
        };

        object content = text;
        if (withHeart || UseWindows7Offsets)
        {
            var label = new TextBlock();
            if (withHeart)
                label.Inlines.Add(new InlineUIContainer(heartIcon) { BaselineAlignment = BaselineAlignment.Center });
            label.Inlines.Add(new Run(text));

            if (UseWindows7Offsets)
                label.RenderTransform = new TranslateTransform(0, Windows7TextOffset);
            content = label;
        }

        var box = new CheckBox
        {
            Tag = name,
            Content = content,
            IsEnabled = enabled,
            VerticalContentAlignment = VerticalAlignment.Center,
            UseLayoutRounding = UsesAero2Template,
        };

        if (UseWindows7Offsets)
            box.RenderTransform = new TranslateTransform(0, Windows7BoxOffset);
        ApplyAero2Style(box);
        if (UseClassicStyle && Application.Current?.TryFindResource("ClassicCheckBox") is Style style)
            box.Style = style;
        return box;
    }

    public static TextBlock RowLabel(string text, bool enabled = true)
    {
        return new TextBlock
        {
            Text = text,
            IsEnabled = enabled,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Left,
        };
    }

    public static Button Toggle(bool enabled = true)
    {
        return new Button
        {
            Content = "Toggle All",
            IsEnabled = enabled,
            Height = 26,
            Margin = new Thickness(0, 4, 0, 0),
        };
    }
}
