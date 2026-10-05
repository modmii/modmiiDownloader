// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Model;
using ModMiiDownloader.Resources;

public class D2xCheckGrid : GroupBox {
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

    private static readonly (int Base, int Slot)[] VWiiRows =
    [
        (38, 248),
        (56, 249),
        (57, 250),
        (58, 251),
    ];

    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly Panel _wiiHost = GridFactory.ScrollHost();
    private readonly Panel _vWiiHost = GridFactory.ScrollHost();
    private readonly Button _wiiToggle = GridFactory.Toggle(enabled: false);
    private readonly Button _vWiiToggle = GridFactory.Toggle(enabled: false);
    private readonly List<CheckBox> _hearts = [];

    private DownloaderConfig? _config;

    public D2xCheckGrid() {
        BuildWiiRows();
        BuildVWiiRows();

        _wiiToggle.Click += OnWiiToggleClick;
        _vWiiToggle.Click += OnVWiiToggleClick;

        _tabs.TabPages.Add(NewPage("Wii", _wiiHost, _wiiToggle));
        _tabs.TabPages.Add(NewPage("vWii", _vWiiHost, _vWiiToggle));

        Controls.Add(_tabs);
    }

    public void Initialize(DownloaderConfig config) {
        _config = config;
        _hearts.Clear();

        foreach ((int baseIos, int[] slots) in WiiRows) {
            foreach (int slot in slots) {
                if (!config.IsRecommendedWiiCios(slot, baseIos)) continue;

                CheckBox? box = CheckBoxTools.Find(this, $"c{slot}_{baseIos}_d2x");
                if (box is not null) _hearts.Add(box);
            }
        }

        foreach ((int baseIos, int slot) in VWiiRows) {
            CheckBox? box = CheckBoxTools.Find(this, $"c{slot}_{baseIos}_d2x_vWii");
            if (box is not null) _hearts.Add(box);
        }
    }

    public void ApplyIcons() {
        int size = Math.Max(8, Font.Height - 4);

        foreach (CheckBox box in _hearts) box.Image = Icons.Get("recommended", size);
    }

    public void Setup(CiosMapSet maps) {
        if (maps.Wii is not null) {
            Text = $"{maps.Wii.Name} cIOSs";
            _wiiToggle.Enabled = true;

            foreach ((int baseIos, int[] _) in WiiRows)
                SetBaseEnabled($"b{baseIos}", $"{baseIos}_d2x$", maps.Wii.HasBase(baseIos));
        }

        if (maps.VWii is null) return;

        _vWiiToggle.Enabled = true;
        foreach ((int baseIos, int _) in VWiiRows)
            SetBaseEnabled($"bv{baseIos}", $"{baseIos}_d2x_vWii$", maps.VWii.HasBase(baseIos));
    }

    public void SelectWiiRecommended() {
        if (_config is null) return;

        CheckBoxTools.Check([.. _config.RecommendedWiiCios
            .Select(cios => CheckBoxTools.Find(this, $"c{cios.Slot}_{cios.Base}_d2x"))
            .OfType<CheckBox>()]);
    }

    public void SelectVWiiRecommended() {
        CheckBoxTools.CheckMatching(this, "_vWii$");
    }

    public string GetSelected() {
        return CheckBoxTools.GetSelected(this);
    }

    public void SelectChild(string name) {
        CheckBoxTools.SelectChild(this, name);
    }

    private void SetBaseEnabled(string labelName, string boxPattern, bool enabled) {
        Control? label = Controls.Find(labelName, searchAllChildren: true).FirstOrDefault();
        label?.Enabled = enabled;

        foreach (CheckBox box in CheckBoxTools.Matching(this, boxPattern)) box.Enabled = enabled;
    }

    private void BuildWiiRows() {
        for (int row = 0; row < WiiRows.Length; row++) {
            (int baseIos, int[] slots) = WiiRows[row];
            int top = row * RowHeight;

            Label caption = GridFactory.RowLabel($"b{baseIos}", $"[{baseIos}]", enabled: false);
            caption.Bounds = new Rectangle(0, top, LabelWidth, RowHeight - 2);
            _wiiHost.Controls.Add(caption);

            for (int i = 0; i < slots.Length; i++) {
                CheckBox box = GridFactory.Box($"c{slots[i]}_{baseIos}_d2x", slots[i].ToString(), enabled: false);
                box.Bounds = new Rectangle(LabelWidth + (i * WiiSlotWidth), top, WiiSlotWidth, RowHeight - 2);
                _wiiHost.Controls.Add(box);
            }
        }
    }

    private void BuildVWiiRows() {
        for (int row = 0; row < VWiiRows.Length; row++) {
            (int baseIos, int slot) = VWiiRows[row];
            int top = row * RowHeight;

            Label caption = GridFactory.RowLabel($"bv{baseIos}", $"[{baseIos}]", enabled: false);
            caption.Bounds = new Rectangle(0, top, LabelWidth, RowHeight - 2);
            _vWiiHost.Controls.Add(caption);

            CheckBox box = GridFactory.Box($"c{slot}_{baseIos}_d2x_vWii", slot.ToString(), enabled: false);
            box.Bounds = new Rectangle(LabelWidth + (SlotColumn(slot) * WiiSlotWidth), top, WiiSlotWidth, RowHeight - 2);
            _vWiiHost.Controls.Add(box);
        }
    }

    private static int SlotColumn(int slot) {
        foreach ((int _, int[] slots) in WiiRows) {
            int index = Array.IndexOf(slots, slot);
            if (index >= 0) return index;
        }

        return 0;
    }

    private static TabPage NewPage(string title, Control host, Button toggle) {
        var page = new TabPage(title) { Padding = new Padding(4), UseVisualStyleBackColor = true };
        page.Controls.Add(host);
        page.Controls.Add(toggle);
        return page;
    }

    private void OnWiiToggleClick(object? sender, EventArgs e) {
        CheckBoxTools.ToggleMatching(this, @"c\d+_\d+_d2x$");
    }

    private void OnVWiiToggleClick(object? sender, EventArgs e) {
        CheckBoxTools.ToggleMatching(this, "_vWii$");
    }
}
