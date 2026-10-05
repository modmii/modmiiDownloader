// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

public class WaninCheckGrid : GroupBox {
    private const int RowHeight = 22;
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

    private readonly Panel _host = GridFactory.ScrollHost();
    private readonly Button _toggle = GridFactory.Toggle();

    public WaninCheckGrid() {
        for (int row = 0; row < Rows.Length; row++) {
            (string label, string suffix) = Rows[row];
            int top = row * RowHeight;

            Label caption = GridFactory.RowLabel($"w{suffix}", label);
            caption.Bounds = new Rectangle(0, top, LabelWidth, RowHeight - 2);
            _host.Controls.Add(caption);

            CheckBox first = GridFactory.Box($"c249_{suffix}", "249");
            first.Bounds = new Rectangle(LabelWidth + 2, top, SlotWidth, RowHeight - 2);
            _host.Controls.Add(first);

            CheckBox second = GridFactory.Box($"c250_{suffix}", "250");
            second.Bounds = new Rectangle(LabelWidth + SlotWidth + 4, top, SlotWidth, RowHeight - 2);
            _host.Controls.Add(second);
        }

        _toggle.Click += OnToggleClick;

        Controls.Add(_host);
        Controls.Add(_toggle);
    }

    public string GetSelected() {
        return CheckBoxTools.GetSelected(this);
    }

    public void SelectChild(string name) {
        CheckBoxTools.SelectChild(this, name);
    }

    private void OnToggleClick(object? sender, EventArgs e) {
        CheckBoxTools.Toggle([.. CheckBoxTools.All(this)]);
    }
}
