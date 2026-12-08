namespace ZYC.Framework.Modules.WebView2Scripts.Abstractions;

/// <summary>
///     Manages the script files in the scripts folder and keeps the injected scripts in step with them.
/// </summary>
/// <remarks>
///     The folder is the source of truth: adding, editing, renaming or deleting a <c>*.js</c> file there is picked up
///     automatically, whoever does it.
/// </remarks>
public interface IWebView2ScriptsManager
{
    /// <summary>
    ///     Gets the full path of the scripts folder.
    /// </summary>
    string ScriptsDirectory { get; }

    /// <summary>
    ///     Gets all scripts in the scripts folder, enabled or not, ordered by name.
    /// </summary>
    /// <returns>The scripts.</returns>
    WebView2Script[] GetScripts();

    /// <summary>
    ///     Gets a script by identifier.
    /// </summary>
    /// <param name="id">The identifier of the script: its file name.</param>
    /// <returns>The script, or <c>null</c> when there is none with that identifier.</returns>
    WebView2Script? GetScript(string id);

    /// <summary>
    ///     Enables or disables a script.
    /// </summary>
    /// <param name="id">The identifier of the script: its file name.</param>
    /// <param name="isEnabled"><c>true</c> to enable the script; <c>false</c> to disable it.</param>
    void SetEnabled(string id, bool isEnabled);

    /// <summary>
    ///     Creates a script file from a template, with a file name not used yet.
    /// </summary>
    /// <returns>The created script.</returns>
    WebView2Script CreateScript();

    /// <summary>
    ///     Reads the scripts folder again now, without waiting for file change notifications.
    /// </summary>
    void Reload();

    /// <summary>
    ///     Occurs after the scripts, their metadata or their enabled state changed. It may be raised on any thread.
    /// </summary>
    event EventHandler? ScriptsChanged;
}
