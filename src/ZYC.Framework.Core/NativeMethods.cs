using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace ZYC.Framework.Core;

[SuppressMessage("ReSharper", "InconsistentNaming")]
public static class NativeMethods
{
    public const int HWND_BROADCAST = 0xffff;

    /// <summary>
    ///     !WARNING Scoped by the mutex id so the broadcast only restores instances of the same app.
    ///     !WARNING Read once at type load, like the mutex itself; a changed mutex-id.override applies after restart.
    /// </summary>
    //!WARNING RegisterWindowMessage accepts at most 255 characters. With the "WM_SHOWME-" prefix, a mutex id longer than
    //!WARNING 245 characters (mutex-id.override has no length limit) makes it fail and return 0, which is WM_NULL.
    //!WARNING The broadcast then does nothing, and MainWindow.ActivateWindowHook shows the window on every WM_NULL.
    public static readonly int WM_SHOWME = RegisterWindowMessage($"WM_SHOWME-{MutexTools.GetMutexId()}");

    [DllImport("user32")]
    public static extern bool PostMessage(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam);

    [DllImport("user32")]
    public static extern bool SendNotifyMessage(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam);

    [DllImport("user32", CharSet = CharSet.Unicode)]
    public static extern int RegisterWindowMessage(string message);

    public const int WM_CLOSE = 0x0010;

    public const int SC_CLOSE = 0xF060;

    public const int WM_SYSCOMMAND = 0x0112;
}