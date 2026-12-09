using ZYC.CoreToolkit.Extensions.Persistence;
using ZYC.Framework.Abstractions;

namespace ZYC.Framework.Core;

/// <summary>
///     Opens files of business data: what users create, such as libraries, documents and histories. Unlike
///     <c>IConfig</c> and <c>IState</c>, such a file is read on first use instead of at startup, is saved after
///     changes instead of only at exit, can be one of many (one per document), and is never reset with the settings.
///     <para>
///         Pending changes of every file opened here are written when the app exits, on the UI thread.
///         Problems that cannot be thrown to a caller, such as an unreadable file moved aside or a failed background
///         write, are logged unless <see cref="JsonFileOptions{T}.OnError" /> is set.
///     </para>
/// </summary>
public interface IDataFileManager
{
    /// <summary>
    ///     Gets the folder for the module that <paramref name="owner" /> belongs to: a folder named after the module
    ///     in <see cref="IAppContext.GetDataDirectory" />. It is created by the first write.
    /// </summary>
    /// <param name="owner">A type of the module, usually the store that keeps the data.</param>
    /// <returns>The folder path.</returns>
    string GetDirectory(Type owner);

    /// <summary>
    ///     Opens a JSON file. It lives as long as the app; its pending changes are written at exit.
    /// </summary>
    /// <typeparam name="T">The type of the file's value.</typeparam>
    /// <param name="options">Where the file is, usually under <see cref="GetDirectory" />, and how it is saved.</param>
    /// <returns>The file. Its value is read when first used.</returns>
    JsonFile<T> OpenJsonFile<T>(JsonFileOptions<T> options) where T : class;

    /// <summary>
    ///     Opens a set of JSON files, one per key, such as one per document. Each file opens on first use; pending
    ///     changes of the open ones are written at exit.
    /// </summary>
    /// <typeparam name="TKey">The key that picks a file.</typeparam>
    /// <typeparam name="T">The type of each file's value.</typeparam>
    /// <param name="optionsOf">The options, path included, of the file for a key.</param>
    /// <param name="comparer">Which keys are the same file. Null means the key type's default equality.</param>
    /// <returns>The set.</returns>
    JsonFileSet<TKey, T> OpenJsonFileSet<TKey, T>(
        Func<TKey, JsonFileOptions<T>> optionsOf,
        IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
        where T : class;

    /// <summary>
    ///     Writes the pending changes of every file opened here. Called when the app exits; a failing file is
    ///     logged and does not stop the others.
    /// </summary>
    void FlushAll();
}
