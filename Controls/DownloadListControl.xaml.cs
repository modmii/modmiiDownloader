// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

public partial class DownloadListControl : UserControl
{
    public event EventHandler<DownloadEntry>? EntryClicked;
    public event EventHandler<DownloadEntry>? EntryDoubleClicked;

    public ObservableCollection<DownloadEntry> Entries { get; } = [];

    private DownloadEntry? _anchor;
    private DownloadEntry? _pressed;
    private DownloadEntry? _dragLast;
    private bool _dragging;
    private bool _dragMoved;
    private bool _dragSelects;

    private readonly DispatcherTimer _edgeScroll = new() { Interval = TimeSpan.FromMilliseconds(60) };

    public DownloadListControl()
    {
        InitializeComponent();
        Items.ItemsSource = Entries;
        _edgeScroll.Tick += (_, _) => ScrollWhileDragging();
    }

    public IEnumerable<DownloadEntry> SelectedEntries => Entries.Where(e => e.IsSelected);

    public int SelectedCount => Entries.Count(e => e.IsSelected);

    public DownloadEntry Add(DownloadEntry entry)
    {
        Entries.Add(entry);
        return entry;
    }

    public void SetEntries(IEnumerable<DownloadEntry> entries)
    {
        Entries.Clear();
        foreach (DownloadEntry entry in entries)
            Entries.Add(entry);
        _anchor = null;
        _dragLast = null;
    }

    public DownloadEntry? Find(string id)
    {
        return Entries.FirstOrDefault(entry => entry.Id == id);
    }

    public void Select(string id)
    {
        DownloadEntry? entry = Find(id);
        if (entry is not null && !entry.Disabled)
            entry.IsSelected = true;
    }

    public void DeselectAll()
    {
        foreach (DownloadEntry entry in Entries)
            entry.IsSelected = false;
    }

    public void ToggleAll()
    {
        bool select = Entries.Any(entry => !entry.Disabled && !entry.IsSelected);
        foreach (DownloadEntry entry in Entries)
        {
            if (entry.Disabled)
                continue;
            entry.IsSelected = select;
        }
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        bool isSelectAll = Platform.IsMac
            ? e.Key == Key.System && e.SystemKey == Key.A
            : e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control;
        if (!isSelectAll)
            return;

        ToggleAll();
        e.Handled = true;
    }

    private static DownloadEntry? EntryFromSource(object? source)
    {
        return (source as FrameworkElement)?.DataContext as DownloadEntry;
    }

    private DownloadEntry? EntryAtPoint(Point pointInItems)
    {
        return Items.InputHitTest(pointInItems) is FrameworkElement fe ? fe.DataContext as DownloadEntry : null;
    }

    private void OnItemsPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DownloadEntry? entry = EntryFromSource(e.OriginalSource);
        if (entry is null)
            return;

        e.Handled = true;

        if (e.ClickCount >= 2)
        {
            if (!entry.Disabled)
                EntryDoubleClicked?.Invoke(this, entry);
            return;
        }

        _pressed = entry;
        _dragMoved = false;

        if (entry.Disabled)
            return;

        Keyboard.Focus(this);

        if ((Keyboard.Modifiers & ModifierKeys.Shift) != 0 && _anchor is not null && Entries.Contains(_anchor))
        {
            ApplyRange(_anchor, entry, _anchor.IsSelected);
            return;
        }

        entry.IsSelected = !entry.IsSelected;

        _anchor = entry;
        _dragLast = entry;
        _dragSelects = entry.IsSelected;
        _dragging = true;
        Items.CaptureMouse();
    }

    private void OnItemsPreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (!_dragging)
            return;

        Point posInScroller = e.GetPosition(Scroller);
        if (posInScroller.Y < 0 || posInScroller.Y > Scroller.ActualHeight)
        {
            _edgeScroll.Start();
            return;
        }

        _edgeScroll.Stop();

        DownloadEntry? entry = EntryAtPoint(e.GetPosition(Items));
        if (entry is not null)
            ExtendDragTo(entry);
    }

    private void OnItemsPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        bool wasDragging = _dragging;
        DownloadEntry? pressed = _pressed;
        _pressed = null;

        if (wasDragging)
            EndDrag();

        if (!_dragMoved && pressed is not null)
            EntryClicked?.Invoke(this, pressed);
    }

    private void OnItemsLostMouseCapture(object sender, MouseEventArgs e)
    {
        EndDrag();
    }

    private void EndDrag()
    {
        _dragging = false;
        _edgeScroll.Stop();
        if (Items.IsMouseCaptured)
            Items.ReleaseMouseCapture();
    }

    private void ExtendDragTo(DownloadEntry entry)
    {
        if (_dragLast is null || ReferenceEquals(entry, _dragLast))
            return;

        ApplyRange(_dragLast, entry, _dragSelects);
        _dragLast = entry;
        _dragMoved = true;
    }

    private void ApplyRange(DownloadEntry from, DownloadEntry to, bool selected)
    {
        int start = Entries.IndexOf(from);
        int end = Entries.IndexOf(to);
        if (start < 0 || end < 0)
            return;
        if (start > end)
            (start, end) = (end, start);

        for (int i = start; i <= end; i++)
        {
            DownloadEntry item = Entries[i];
            if (item.Disabled)
                continue;
            item.IsSelected = selected;
        }
    }

    private void ScrollWhileDragging()
    {
        if (!_dragging)
        {
            _edgeScroll.Stop();
            return;
        }

        Point posInScroller = Mouse.GetPosition(Scroller);
        if (posInScroller.Y < 0)
            Scroller.LineUp();
        else if (posInScroller.Y > Scroller.ActualHeight)
            Scroller.LineDown();
        else
            return;

        DownloadEntry? entry = EntryAtPoint(Mouse.GetPosition(Items));
        if (entry is not null)
            ExtendDragTo(entry);
    }
}
