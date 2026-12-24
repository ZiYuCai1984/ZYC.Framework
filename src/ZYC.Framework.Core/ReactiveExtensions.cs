using System.ComponentModel;
using System.Diagnostics;
using System.Reactive.Linq;
using System.Windows.Input;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.Abstractions.Settings;

namespace ZYC.Framework.Core;

// ReSharper disable SuspiciousTypeConversion.Global
public static class ReactiveExtensions
{
    public static SynchronizationContext? UISynchronizationContext { get; private set; }

    public static IObservable<T> ObserveAnyChange<T>(this T persistedData) where T : IPersistedData
    {
        if (persistedData is not INotifyPropertyChanged t)
        {
            throw new InvalidOperationException();
        }

        return Observable
            .FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                h => t.PropertyChanged += h,
                h => t.PropertyChanged -= h)
            //!WARNING // Retrieve directly from the Sender provided by EventPattern to avoid closure capturing of external variables.
            .Select(e => (T)e.Sender!);
    }

    public static IObservable<T> ObserveProperty<T>(this T persistedData, string propertyName)
    {
        if (persistedData is not INotifyPropertyChanged t)
        {
            throw new InvalidOperationException();
        }

        return Observable
            .FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                h => t.PropertyChanged += h,
                h => t.PropertyChanged -= h)
            .Where(e => string.Equals(e.EventArgs.PropertyName, propertyName, StringComparison.Ordinal))
            .Select(e => (T)e.Sender!);
    }

    /// <summary>
    ///     Observes changes to any of the named properties through a single
    ///     <see cref="INotifyPropertyChanged.PropertyChanged" /> subscription. As with
    ///     <see cref="ObserveProperty{T}" />, a change raised with a null or empty property name is ignored.
    /// </summary>
    public static IObservable<T> ObserveProperties<T>(this T persistedData, params string[] propertyNames)
    {
        if (persistedData is not INotifyPropertyChanged t)
        {
            throw new InvalidOperationException();
        }

        return Observable
            .FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                h => t.PropertyChanged += h,
                h => t.PropertyChanged -= h)
            .Where(e => e.EventArgs.PropertyName is { } name && propertyNames.Contains(name))
            .Select(e => (T)e.Sender!);
    }

    /// <summary>
    ///     Observes every <see cref="INotifyPropertyChanged.PropertyChanged" />, including those raised with a null or
    ///     empty property name to signal that all properties changed.
    /// </summary>
    public static IObservable<PropertyChangedEventArgs> ObservePropertyChanged(this INotifyPropertyChanged source)
    {
        return Observable
            .FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                h => source.PropertyChanged += h,
                h => source.PropertyChanged -= h)
            .Select(e => e.EventArgs);
    }

    /// <summary>
    ///     Observes <see cref="ICommand.CanExecuteChanged" />. The sender is not used, because commands that forward
    ///     <see cref="CommandManager.RequerySuggested" /> may raise it without one.
    /// </summary>
    public static IObservable<EventArgs> ObserveCanExecuteChanged(this ICommand command)
    {
        return Observable
            .FromEventPattern<EventHandler, EventArgs>(
                h => command.CanExecuteChanged += h,
                h => command.CanExecuteChanged -= h)
            .Select(e => e.EventArgs);
    }

    /// <summary>
    ///     Calls <paramref name="onChanged" /> on the UI thread after the named properties stop changing for 250 ms,
    ///     skipping the call when <paramref name="valueSelector" /> returns the same value as last time.
    ///     Intended for search boxes that filter a collection view.
    /// </summary>
    public static IDisposable SubscribeFilterChanged<TValue>(
        this INotifyPropertyChanged source,
        Func<TValue> valueSelector,
        Action onChanged,
        params string[] propertyNames)
    {
        return Observable
            .FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                h => source.PropertyChanged += h,
                h => source.PropertyChanged -= h)
            .Where(e => e.EventArgs.PropertyName is { } name && propertyNames.Contains(name))
            .Select(_ => valueSelector())
            .Throttle(TimeSpan.FromMilliseconds(250))
            .DistinctUntilChanged()
            .ObserveOnUI()
            .Subscribe(_ => onChanged());
    }

    public static IObservable<TSource> ObserveOnUI<TSource>(this IObservable<TSource> source)
    {
        if (UISynchronizationContext == null)
        {
            DebuggerTools.Break();
        }

        Debug.Assert(UISynchronizationContext != null);
        return source.ObserveOn(UISynchronizationContext);
    }

    internal static void SetSynchronizationContext(SynchronizationContext context)
    {
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (context == null)
        {
            DebuggerTools.Break();
        }

        UISynchronizationContext = context;
    }
}