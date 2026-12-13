using ZYC.Framework.Core;

namespace ZYC.Framework;

internal partial class Program
{
    private static Mutex? Mutex { get; set; }

    private static void EnsureSingleInstance(Uri? startupUri)
    {
        //!WARNING Regardless of whether it is a singleton or not, the message should be sent first.
        //!WARNING Use SendNotifyMessage replaced the PostMessage fix bug about restore hidden window on relaunch
        NativeMethods.SendNotifyMessage(
            NativeMethods.HWND_BROADCAST,
            NativeMethods.WM_SHOWME,
            IntPtr.Zero,
            IntPtr.Zero);

        var mutexId = MutexTools.GetMutexId();
        if (string.IsNullOrEmpty(mutexId))
        {
            return;
        }

        //!WARNING A mutex name is limited to 260 characters (MAX_PATH). mutex-id.override has no length limit, so a longer
        //!WARNING mutex id makes new Mutex throw an ArgumentException here, outside the try below, and startup fails.
        Mutex = new Mutex(true, mutexId);
        try
        {
            if (Mutex.WaitOne(TimeSpan.FromSeconds(3), false))
            {
                return;
            }
        }
        catch (AbandonedMutexException)
        {
            //!WARNING Do not release Mutex manually, this exception will be triggered here.
            return;
        }
        catch
        {
            return;
        }


        SendStartupUriToCurrentInstance(startupUri);
        AppContext.FocusExitProcess();
    }

    private static void SendStartupUriToCurrentInstance(Uri? startupUri)
    {
        if (startupUri == null)
        {
            return;
        }

        var pipeName = GetStartupUriPipeName();
        if (string.IsNullOrWhiteSpace(pipeName))
        {
            return;
        }

        StartupUriPipeClient.TrySend(pipeName, startupUri);
    }

    private static string GetStartupUriPipeName()
    {
        return MutexTools.GetMutexId();
    }
}