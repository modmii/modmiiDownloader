// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Model;
using ModMiiDownloader.Resources;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

public sealed class DownloadEntry : INotifyPropertyChanged
{
    public DownloadEntry(DownloadItemInfo info, string page, string category)
    {
        Info = info;
        Id = info.Id;
        Name = info.Name;
        Page = page;
        Category = category;
    }

    public DownloadEntry(string id, string name, string iconKey)
    {
        Id = id;
        Name = name;
        IsCheckBox = true;
        CheckBoxIconKey = iconKey;
    }

    public static DownloadEntry Placeholder(string text)
    {
        return new("", text, Icons.Blank) { IsPlaceholder = true };
    }

    public DownloadItemInfo? Info { get; }
    public string Id { get; }
    public string Name { get; }
    public string? Page { get; }
    public string? Category { get; }

    public bool IsCheckBox { get; }
    public bool IsPlaceholder { get; private init; }
    private string? CheckBoxIconKey { get; }

    public string? Url => Info?.Url;
    public bool IsLink => Url is not null;
    public string? Warning => Info?.Warning;
    public string? ToolTip => Info?.ToolTip;
    public bool Disabled => IsPlaceholder || (Info?.Disabled ?? false);

    private bool _visited;

    public bool Visited
    {
        get => _visited;
        set => SetField(ref _visited, value);
    }

    private bool _isSelected;

    public bool IsSelected
    {
        get => _isSelected;
        set => SetField(ref _isSelected, value);
    }

    public string IconKey
    {
        get
        {
            if (IsCheckBox)
                return CheckBoxIconKey ?? Icons.Blank;
            if (Info is null)
                return Icons.Blank;

            if (Info.HasTag("recommended"))
                return "recommended";
            if (Info.HasTag("semi-recommended"))
                return "semiRecommended";
            if (Info.HasTag("auto-updates"))
                return "update";
            if (Info.HasTag("semi-auto-updates"))
                return "semiAutoUpdate";
            return Icons.Blank;
        }
    }

    public bool Matches(string sanitizedQuery)
    {
        if (Search.Sanitize(Name).Contains(sanitizedQuery))
            return true;

        return Info?.AltNames?.Any(alt => Search.Sanitize(alt).Contains(sanitizedQuery))
               ?? false;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
