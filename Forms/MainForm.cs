// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

using ModMiiDownloader.Controls;
using ModMiiDownloader.Model;
using ModMiiDownloader.Resources;
using System.Text;

namespace ModMiiDownloader.Forms
{
    public partial class MainForm : Form
    {
        private const string UnknownD2xRev = "korboscrewedup";

        private readonly Dictionary<string, DownloadListSection> _sections = new(StringComparer.Ordinal);
        private readonly DownloaderConfig _config;
        private readonly string? _d2xRev;

        private bool _enterD2xSettings;
        private bool _restoring;

        public MainForm(DownloaderConfig config) {
            _config = config;

            InitializeComponent();
            Icon = Icons.App;

            string? queue = QueueVars.Read(config.Paths.TempCheck);
            if (queue is not null) {
                Dictionary<string, string> vars = QueueVars.Parse(queue);
                _d2xRev = vars.TryGetValue("d2x-beta-rev", out string? rev) && rev != "" ? rev : UnknownD2xRev;
            }

            cboChannelEffect.SelectedIndex = 0;

            RegisterSections();
            themeGrid.Initialize(config);
            d2xGrid.Initialize(config);

            LoadContent();
            WireEvents();

            if (queue is not null) RestoreQueue(queue);

            Font = SystemFonts.MessageBoxFont ?? Font;
            ApplyIcons();
            UpdateStatus();
        }

        public DownloaderConfig Config => _config;

        public string? D2xRev => _d2xRev;

        public IReadOnlyDictionary<string, DownloadListSection> SectionsByCategory => _sections;

        public IEnumerable<Control> CheckBoxRoots => [d2xGrid, waninGrid, themeGrid];

        private void RegisterSections() {
            foreach (DownloadListSection section in FindSections(this)) _sections[section.Category] = section;
        }

        private static IEnumerable<DownloadListSection> FindSections(Control root) {
            foreach (Control child in root.Controls) {
                if (child is DownloadListSection section && section.Category.Length > 0) yield return section;

                foreach (DownloadListSection nested in FindSections(child)) yield return nested;
            }
        }

        private void LoadContent() {
            foreach (DownloadListSection section in _sections.Values) section.Load(_config);

            d2xGrid.Setup(CiosMapSet.Load(_config.Paths, _d2xRev));
        }

        private void WireEvents() {
            btnD2xSettings.Click += OnD2xSettingsClick;
            btnWiiRecommended.Click += OnWiiRecommendedClick;
            btnVWiiRecommended.Click += OnVWiiRecommendedClick;
            btnSearch.Click += OnSearchClick;
            btnDownload.Click += OnDownloadClick;
            statusStrip.Click += OnSearchClick;
            statusLabel.Click += OnSearchClick;

            AcceptButton = btnDownload;

            foreach (DownloadListSection section in _sections.Values)
                section.List.ItemSelectionChanged += OnSelectionChanged;

            foreach (Control root in CheckBoxRoots) {
                foreach (CheckBox box in CheckBoxTools.All(root))
                    box.CheckedChanged += OnCheckedChanged;
            }
        }

        private void ApplyIcons() {
            int tabIcon = Font.Height + 5;
            var images = new ImageList {
                ImageSize = new Size(tabIcon, tabIcon),
                ColorDepth = ColorDepth.Depth32Bit,
            };

            for (int i = 1; i <= tabs.TabCount; i++) images.Images.Add(i.ToString(), Icons.Get(i.ToString(), tabIcon));

            ImageList? old = tabs.ImageList;
            tabs.ImageList = images;
            old?.Dispose();

            for (int i = 0; i < tabs.TabCount; i++) tabs.TabPages[i].ImageKey = (i + 1).ToString();

            tabs.ItemSize = new Size(Math.Max(1, (tabs.Width - 8) / tabs.TabCount), tabIcon + 14);

            int buttonIcon = Font.Height + 1;
            btnSearch.Image = Icons.Get("search", buttonIcon);
            btnDownload.Image = Icons.Get("download", buttonIcon);
            btnWiiRecommended.Image = Icons.Get("recommended", buttonIcon);
            btnVWiiRecommended.Image = Icons.Get("recommended", buttonIcon);

            picRecommended.Image = Icons.Get("recommended", picRecommended.Height);
            picAutoUpdate.Image = Icons.Get("update", picAutoUpdate.Height);
            picSemiRecommended.Image = Icons.Get("semiRecommended", picSemiRecommended.Height);
            picSemiAutoUpdate.Image = Icons.Get("semiAutoUpdate", picSemiAutoUpdate.Height);

            d2xGrid.ApplyIcons();
        }

        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            ClampToWorkArea();
        }

        private void ClampToWorkArea() {
            Rectangle work = Screen.FromControl(this).WorkingArea;
            if (Width <= work.Width && Height <= work.Height) return;

            AutoScaleMode = AutoScaleMode.None;

            for (int pass = 0; pass < 4 && (Width > work.Width || Height > work.Height); pass++) {
                float factor = Math.Min(work.Width / (float)Width, work.Height / (float)Height);
                if (factor >= 0.999f || Font.SizeInPoints * factor < 5f) break;

                ScaleFonts(this, factor);
                Font = new Font(Font.FontFamily, Font.SizeInPoints * factor, Font.Style);
                Scale(new SizeF(factor, factor));
            }

            ApplyIcons();
            Location = new Point(
                work.X + ((work.Width - Width) / 2),
                work.Y + ((work.Height - Height) / 2));
        }

        private static void ScaleFonts(Control root, float factor) {
            foreach (Control child in root.Controls) {
                if (child.Parent is not null && !ReferenceEquals(child.Font, child.Parent.Font))
                    child.Font = new Font(child.Font.FontFamily, child.Font.SizeInPoints * factor, child.Font.Style);

                ScaleFonts(child, factor);
            }
        }

        private void OnSelectionChanged(object? sender, ListViewItemSelectionChangedEventArgs e) {
            UpdateStatus();
        }

        private void OnCheckedChanged(object? sender, EventArgs e) {
            UpdateStatus();
        }

        private void OnD2xSettingsClick(object? sender, EventArgs e) {
            _enterD2xSettings = true;
            Close();
        }

        private void OnWiiRecommendedClick(object? sender, EventArgs e) {
            d2xGrid.SelectWiiRecommended();
        }

        private void OnVWiiRecommendedClick(object? sender, EventArgs e) {
            d2xGrid.SelectVWiiRecommended();
        }

        private void OnDownloadClick(object? sender, EventArgs e) {
            Close();
        }

        private void OnSearchClick(object? sender, EventArgs e) {
            using (var dialog = new SearchForm(this)) dialog.ShowDialog(this);

            UpdateStatus();
        }

        public string MakeQueue() {
            var builder = new StringBuilder();

            foreach (DownloadListSection section in _sections.Values) builder.Append(section.GetSelected());

            builder.Append(waninGrid.GetSelected());
            builder.Append(d2xGrid.GetSelected());
            builder.Append(themeGrid.GetSelected());
            builder.Append(QueueVars.Line("effect", cboChannelEffect.SelectedItem?.ToString() ?? ""));
            builder.Append(QueueVars.Line("nextpage", (tabs.SelectedIndex + 1).ToString()));

            return builder.ToString();
        }

        private void RestoreQueue(string queue) {
            _restoring = true;
            try {
                Dictionary<string, string> vars = QueueVars.Parse(queue);

                if (vars.TryGetValue("effect", out string? effect) && effect != "") {
                    int index = cboChannelEffect.Items.IndexOf(effect);
                    if (index >= 0) cboChannelEffect.SelectedIndex = index;
                }

                if (vars.TryGetValue("nextpage", out string? nextPage) &&
                    int.TryParse(nextPage, out int page) &&
                    page >= 1 && page <= tabs.TabPages.Count) {
                    tabs.SelectedIndex = page - 1;
                }

                IEnumerable<string> queued = vars
                    .Where(pair => pair.Value == "*" || pair.Key is "No-Spin" or "Spin" or "Fast-Spin")
                    .Select(pair => pair.Key);

                foreach (string key in queued) {
                    foreach (DownloadListSection section in _sections.Values) section.SelectChild(key);

                    waninGrid.SelectChild(key);
                    d2xGrid.SelectChild(key);
                    themeGrid.SelectChild(key);
                }
            } finally {
                _restoring = false;
            }
        }

        private void SaveQueue() {
            string queue = MakeQueue();
            if (_enterD2xSettings) queue += QueueVars.Line("nextgoto", "betaswitch");

            if (!QueueVars.Write(_config.Paths.TempCheck, queue))
                Log.Write("Could not write the queue to any of the configured locations.");
        }

        protected override void OnFormClosing(FormClosingEventArgs e) {
            SaveQueue();
            base.OnFormClosing(e);
        }

        public void UpdateStatus() {
            if (_restoring) return;

            int count = CountQueued();
            string text = count switch {
                0 => "No items",
                1 => "1 item",
                _ => $"{count} items",
            };

            statusLabel.Text = $"{text} in queue";
        }

        private int CountQueued() {
            int count = _sections.Values.Sum(section => section.List.SelectedCount);

            foreach (Control root in CheckBoxRoots)
                count += CheckBoxTools.All(root).Count(box => box.Enabled && box.Checked);

            return count;
        }
    }
}
