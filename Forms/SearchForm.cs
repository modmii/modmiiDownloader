// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

using ModMiiDownloader.Controls;
using ModMiiDownloader.Model;
using ModMiiDownloader.Resources;
using System.Text.RegularExpressions;

namespace ModMiiDownloader.Forms
{
    public partial class SearchForm : Form
    {
        private static readonly Regex CiosName = new(@"^c(\d+)_(\d+)_", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private readonly MainForm _main;
        private readonly DownloaderConfig _config;
        private readonly HashSet<string> _originalIds = [];

        public SearchForm(MainForm main) {
            _main = main;
            _config = main.Config;

            InitializeComponent();
            Icon = Icons.App;
            Font = main.Font;

            CueBanner.Set(txtQuery, "Enter query here...");

            secResults.HideToggle();
            secQueue.HideToggle();

            int buttonIcon = Font.Height + 1;
            btnAdd.Image = Icons.Get("plus", buttonIcon);
            btnRemove.Image = Icons.Get("minus", buttonIcon);

            txtQuery.TextChanged += OnQueryChanged;
            btnAdd.Click += OnAddClick;
            btnRemove.Click += OnRemoveClick;
            btnDone.Click += OnDoneClick;
            secResults.List.EntryDoubleClicked += OnResultDoubleClicked;
            secQueue.List.EntryDoubleClicked += OnQueueDoubleClicked;

            AcceptButton = btnDone;

            PopulateQueue();
        }

        private IEnumerable<DownloadEntry> QueueEntries => secQueue.List.Entries;

        private HashSet<string> QueueIds => QueueEntries.Select(entry => entry.Id).ToHashSet(StringComparer.Ordinal);

        private void PopulateQueue() {
            foreach (DownloadListSection section in _main.SectionsByCategory.Values) {
                foreach (DownloadEntry entry in section.SelectedEntries) secQueue.List.Add(entry);
            }

            foreach (Control root in _main.CheckBoxRoots) {
                foreach (CheckBox box in CheckBoxTools.All(root).Where(box => box.Enabled && box.Checked)) {
                    DownloadEntry? entry = CheckBoxEntry(box.Name);
                    if (entry is not null) secQueue.List.Add(entry);
                }
            }

            Sort(secQueue.List);

            foreach (string id in QueueIds) _originalIds.Add(id);
        }

        private DownloadEntry? CheckBoxEntry(string name) {
            string? display = _config.CheckboxDisplayName(name);
            if (display is null) return null;

            if (display.Contains("PLACEHOLDER") && _main.D2xRev is not null)
                display = display.Replace("PLACEHOLDER", $"d2x-v{_main.D2xRev}");

            return new DownloadEntry(name, display, CheckBoxIcon(name));
        }

        private string CheckBoxIcon(string name) {
            Match match = CiosName.Match(name);
            return !match.Success
                ? Icons.Blank
                : _config.IsRecommendedWiiCios(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value))
                ? "recommended"
                : Icons.Blank;
        }

        private static void Sort(DownloadListView list) {
            List<ListViewItem> items = [.. list.Items.Cast<ListViewItem>()];
            items.Sort((left, right) => string.Compare(left.Text, right.Text, StringComparison.OrdinalIgnoreCase));

            list.BeginUpdate();
            list.Items.Clear();
            foreach (ListViewItem item in items) list.Items.Add(item);
            list.EndUpdate();
        }

        private void OnQueryChanged(object? sender, EventArgs e) {
            RunSearch(txtQuery.Text);
        }

        private void RunSearch(string query) {
            string clean = Sanitize(query);
            secResults.List.Items.Clear();

            if (clean.Length == 0) return;

            HashSet<string> queued = QueueIds;
            var matches = new List<DownloadEntry>();

            foreach (KeyValuePair<string, Dictionary<string, DownloadCategory>> pageEntry in _config.DownloadList) {
                string page = pageEntry.Key;
                foreach (KeyValuePair<string, DownloadCategory> categoryEntry in pageEntry.Value) {
                    string category = categoryEntry.Key;
                    matches.AddRange(_config.Items(page, category)
                        .Where(info => !queued.Contains(info.Id) && !info.HiddenHere)
                        .Select(info => new DownloadEntry(info, page, category))
                        .Where(entry => entry.Matches(clean)));
                }
            }

            matches.AddRange(MatchingCheckBoxes(clean, queued));
            matches.Sort((left, right) => string.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase));

            foreach (DownloadEntry entry in matches) secResults.List.Add(entry);

            if (matches.Count == 0) secResults.List.Add(DownloadEntry.Placeholder($"No results for \"{query}\""));
        }

        private IEnumerable<DownloadEntry> MatchingCheckBoxes(string clean, HashSet<string> queued) {
            foreach (Control root in _main.CheckBoxRoots) {
                foreach (CheckBox box in CheckBoxTools.All(root)) {
                    if (!box.Enabled || box.Checked || queued.Contains(box.Name)) continue;

                    string? display = _config.CheckboxDisplayName(box.Name);
                    if (display is null) continue;

                    if (!Sanitize(display).Contains(clean, StringComparison.Ordinal) &&
                        !Sanitize(box.Name).Contains(clean, StringComparison.Ordinal)) {
                        continue;
                    }

                    DownloadEntry? entry = CheckBoxEntry(box.Name);
                    if (entry is not null) yield return entry;
                }
            }
        }

        private static string Sanitize(string text) {
            return Model.Search.Sanitize(text);
        }

        private void RefreshResults() {
            secResults.List.DeselectAll();
            RunSearch(txtQuery.Text);
        }

        private void OnResultDoubleClicked(object? sender, DownloadEntryEventArgs e) {
            AddToQueue(e.Entry);
            BeginInvoke(RefreshResults);
        }

        private void OnQueueDoubleClicked(object? sender, DownloadEntryEventArgs e) {
            RemoveFromQueue(e.Entry);
            BeginInvoke(RefreshResults);
        }

        private void OnAddClick(object? sender, EventArgs e) {
            foreach (DownloadEntry entry in secResults.SelectedEntries.ToList()) AddToQueue(entry);
            RefreshResults();
        }

        private void OnRemoveClick(object? sender, EventArgs e) {
            foreach (DownloadEntry entry in secQueue.SelectedEntries.ToList()) RemoveFromQueue(entry);
            RefreshResults();
        }

        private void OnDoneClick(object? sender, EventArgs e) {
            Close();
        }

        private void AddToQueue(DownloadEntry entry) {
            if (entry.Disabled || QueueIds.Contains(entry.Id)) return;

            secQueue.List.Add(entry);
            Sort(secQueue.List);
        }

        private void RemoveFromQueue(DownloadEntry entry) {
            ListViewItem? item = secQueue.List.Find(entry.Id);
            if (item is not null) secQueue.List.Items.Remove(item);
        }

        protected override void OnFormClosing(FormClosingEventArgs e) {
            HashSet<string> current = QueueIds;
            if (current.SetEquals(_originalIds)) {
                base.OnFormClosing(e);
                return;
            }

            switch (Confirm(current)) {
                case DialogResult.Yes:
                    Apply();
                    break;
                case DialogResult.Cancel:
                    e.Cancel = true;
                    return;
            }

            base.OnFormClosing(e);
        }

        private DialogResult Confirm(HashSet<string> current) {
            int added = current.Except(_originalIds).Count();
            int removed = _originalIds.Except(current).Count();

            var details = new List<string>();
            if (added > 0) details.Add($"{added} new item{(added > 1 ? "s" : "")}");
            if (removed > 0) details.Add($"{removed} removed item{(removed > 1 ? "s" : "")}");

            string text = "Do you want to save your changes?";
            if (details.Count > 0) text += $"\n\n{string.Join("\n", details)}";

            return MessageBox.Show(this, text, "Search", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        }

        private void Apply() {
            foreach (DownloadListSection section in _main.SectionsByCategory.Values) section.DeselectAll();
            foreach (Control root in _main.CheckBoxRoots) CheckBoxTools.UncheckAll(root);

            foreach (DownloadEntry entry in QueueEntries) {
                if (entry.IsCheckBox) {
                    foreach (Control root in _main.CheckBoxRoots) CheckBoxTools.SelectChild(root, entry.Id);
                    continue;
                }

                if (entry.Category is not null &&
                    _main.SectionsByCategory.TryGetValue(entry.Category, out DownloadListSection? section)) {
                    section.SelectChild(entry.Id);
                }
            }
        }
    }
}
