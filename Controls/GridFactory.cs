// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

internal static class GridFactory {
    public static CheckBox Box(string name, string text, bool enabled = true) {
        return new() {
            Name = name,
            Text = text,
            AutoSize = false,
            Enabled = enabled,
            FlatStyle = FlatStyle.Standard,
            ImageAlign = ContentAlignment.MiddleLeft,
            TextImageRelation = TextImageRelation.ImageBeforeText,
            UseVisualStyleBackColor = true,
        };
    }

    public static Label RowLabel(string name, string text, bool enabled = true) {
        return new() {
            Name = name,
            Text = text,
            AutoSize = false,
            Enabled = enabled,
            TextAlign = ContentAlignment.MiddleLeft,
        };
    }

    public static Button Toggle(bool enabled = true) {
        return new() {
            Text = "Toggle All",
            Enabled = enabled,
            Dock = DockStyle.Bottom,
            Height = 26,
            FlatStyle = FlatStyle.System,
        };
    }

    public static Panel ScrollHost() {
        return new() {
            Dock = DockStyle.Fill,
            AutoScroll = true,
        };
    }
}
