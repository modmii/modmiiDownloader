// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Controls;

using ModMiiDownloader.Resources;
using System.Windows.Media;

public static class LegendIcons
{
    public static ImageSource Recommended => Icons.Get("recommended", 16);
    public static ImageSource AutoUpdate => Icons.Get("update", 16);
    public static ImageSource SemiRecommended => Icons.Get("semiRecommended", 16);
    public static ImageSource SemiAutoUpdate => Icons.Get("semiAutoUpdate", 16);
    public static ImageSource Search => Icons.Get("search", 16);
    public static ImageSource Download => Icons.Get("download", 16);
    public static ImageSource Plus => Icons.Get("plus", 16);
    public static ImageSource Minus => Icons.Get("minus", 16);
}
