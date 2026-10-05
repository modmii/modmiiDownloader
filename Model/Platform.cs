// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ModMiiDownloader.Model;

using System;
using System.Runtime.InteropServices;

public static class Platform
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string moduleName);

    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true)]
    private static extern IntPtr GetProcAddress(IntPtr module, string procName);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void WineGetHostVersion(out IntPtr sysname, out IntPtr release);

    private static readonly string? HostOS = GetHostOS();

    public static bool IsWine => HostOS is not null;

    public static bool IsMac => HostOS == "Darwin";

    public static bool IsWayland { get; } =
        string.Equals(Environment.GetEnvironmentVariable("WINE_HOST_XDG_SESSION_TYPE"), "wayland",
            StringComparison.OrdinalIgnoreCase);

    private static string? GetHostOS()
    {
        IntPtr proc = GetProcAddress(GetModuleHandle("ntdll.dll"), "wine_get_host_version");
        if (proc == IntPtr.Zero)
            return null;

        Marshal.GetDelegateForFunctionPointer<WineGetHostVersion>(proc)(out IntPtr sysname, out _);
        return Marshal.PtrToStringAnsi(sysname) ?? string.Empty;
    }
}
