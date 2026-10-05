// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Model;
using System.ComponentModel;

public class ThemeGrid : Panel {
    private const string ThemesUrl = "https://modmii.github.io/WiiThemes.html";
    private const string StockTheme = "Original";

    private const int LabelWidth = 81;
    private const int HeaderHeight = 53;

    private static readonly string[] DesignThemes =
        [StockTheme, "DarkWii_Red", "DarkWii_Green", "DarkWii_Blue", "DarkWii_Orange"];

    private static readonly (string Caption, string Key, bool HasWads)[] Rows =
    [
        ("4.3U", "43U", true),
        ("4.2U", "42U", true),
        ("4.1U", "41U", true),
        ("4.3E", "43E", true),
        ("4.2E", "42E", true),
        ("4.1E", "41E", true),
        ("4.3J", "43J", true),
        ("4.2J", "42J", true),
        ("4.1J", "41J", true),
        ("4.3K", "43K", true),
        ("4.2K", "42K", true),
        ("4.1K", "41K", true),
        ("vWii U", "vU", false),
        ("vWii E", "vE", false),
        ("vWii J", "vJ", false),
    ];

    private readonly List<Column> _columns = [];

    public ThemeGrid() {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) Build(DesignThemes);
    }

    public void Initialize(DownloaderConfig config) {
        Build(config.Themes);
    }

    public string GetSelected() {
        return CheckBoxTools.GetSelected(this);
    }

    public void SelectChild(string name) {
        CheckBoxTools.SelectChild(this, name);
    }

    private void Build(IEnumerable<string> themes) {
        Controls.Clear();
        _columns.Clear();
        BuildColumns(themes);

        if (_columns.Count == 0) return;

        int cellWidth = (Width - LabelWidth) / _columns.Count;
        int rowHeight = (Height - HeaderHeight) / Rows.Length;

        Button youtube = HeaderButton("Youtube\nPreview");
        youtube.Name = "youtube";
        youtube.Bounds = new Rectangle(1, 1, LabelWidth - 2, HeaderHeight - 2);
        youtube.Click += OnYoutubeClick;
        Controls.Add(youtube);

        for (int column = 0; column < _columns.Count; column++) {
            string pattern = _columns[column].TogglePattern;
            Button header = HeaderButton(_columns[column].Caption);
            header.Bounds = new Rectangle(LabelWidth + (column * cellWidth) + 1, 1, cellWidth - 2, HeaderHeight - 2);
            header.Click += (_, _) => CheckBoxTools.ToggleMatching(this, pattern);
            Controls.Add(header);
        }

        for (int row = 0; row < Rows.Length; row++) {
            (string caption, string key, bool hasWads) = Rows[row];
            int top = HeaderHeight + (row * rowHeight);

            Button rowButton = HeaderButton(caption);
            rowButton.Name = $"s{key}";
            rowButton.Bounds = new Rectangle(1, top + 1, LabelWidth - 2, rowHeight - 2);
            rowButton.Click += (_, _) => CheckBoxTools.ToggleMatching(this, key);
            Controls.Add(rowButton);

            for (int column = 0; column < _columns.Count; column++) {
                if (_columns[column].IsWad && !hasWads) continue;

                CheckBox box = ThemeBox(_columns[column].VariableFor(key));
                box.Bounds = new Rectangle(LabelWidth + (column * cellWidth), top, cellWidth, rowHeight);
                Controls.Add(box);
            }
        }
    }

    private void BuildColumns(IEnumerable<string> themes) {
        IList<string> list = themes as IList<string> ?? [.. themes];

        foreach (string theme in list) _columns.Add(new Column(theme, IsWad: false));

        foreach (string theme in list.Where(theme => theme != StockTheme))
            _columns.Add(new Column(theme, IsWad: true));
    }

    private static void OnYoutubeClick(object? sender, EventArgs e) {
        DownloadListSection.OpenUrl(ThemesUrl);
    }

    private sealed record Column(string Theme, bool IsWad) {
        public string Caption {
            get {
                string name = Theme == StockTheme ? Theme : Theme.Split('_').Last();
                return $"{name}\n{(IsWad ? "WAD" : Theme == StockTheme ? "APP" : "CSM")}";
            }
        }

        private string Prefix => Theme == StockTheme ? "O_" : $"{Theme}_";

        public string VariableFor(string row) {
            return IsWad ? $"{Prefix}{row}_W" : $"{Prefix}{row}";
        }

        public string TogglePattern => IsWad
            ? $@"{Prefix}\d\d._W"
            : Theme == StockTheme
                ? "O_"
                : $@"{Prefix}...?$";
    }

    private static Button HeaderButton(string caption) {
        return new() {
            Text = caption,
            FlatStyle = FlatStyle.System,
            TextAlign = ContentAlignment.MiddleCenter,
        };
    }

    private static CheckBox ThemeBox(string name) {
        return new() {
            Name = name,
            Text = "",
            AutoSize = false,
            CheckAlign = ContentAlignment.MiddleCenter,
            UseVisualStyleBackColor = true,
        };
    }
}
