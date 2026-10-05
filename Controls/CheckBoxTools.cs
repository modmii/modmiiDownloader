// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Model;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Controls;

public static class CheckBoxTools
{
    public static IEnumerable<CheckBox> Matching(IReadOnlyDictionary<string, CheckBox> boxes, string pattern)
    {
        var regex = new Regex(pattern, RegexOptions.CultureInvariant);
        return boxes.Where(pair => regex.IsMatch(pair.Key)).Select(pair => pair.Value);
    }

    public static void Toggle(IEnumerable<CheckBox> boxes)
    {
        IList<CheckBox> list = boxes as IList<CheckBox> ?? [.. boxes];
        bool check = list.Any(box => box.IsEnabled && box.IsChecked != true);

        foreach (CheckBox box in list.Where(box => box.IsEnabled))
            box.IsChecked = check;
    }

    public static void Check(IEnumerable<CheckBox> boxes)
    {
        foreach (CheckBox box in boxes.Where(box => box.IsEnabled))
            box.IsChecked = true;
    }

    public static void ToggleMatching(IReadOnlyDictionary<string, CheckBox> boxes, string pattern)
    {
        Toggle([.. Matching(boxes, pattern)]);
    }

    public static void CheckMatching(IReadOnlyDictionary<string, CheckBox> boxes, string pattern)
    {
        Check([.. Matching(boxes, pattern)]);
    }

    public static string GetSelected(IReadOnlyDictionary<string, CheckBox> boxes)
    {
        var builder = new StringBuilder();

        foreach (KeyValuePair<string, CheckBox> entry in boxes)
            builder.Append(QueueVars.Line(entry.Key, entry.Value.IsEnabled && entry.Value.IsChecked == true));

        return builder.ToString();
    }

    public static void SelectChild(IReadOnlyDictionary<string, CheckBox> boxes, string name)
    {
        if (boxes.TryGetValue(name, out CheckBox? box))
            box.IsChecked = true;
    }

    public static void UncheckAll(IReadOnlyDictionary<string, CheckBox> boxes)
    {
        foreach (CheckBox box in boxes.Values)
            box.IsChecked = false;
    }
}
