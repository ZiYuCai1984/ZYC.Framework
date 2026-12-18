using System.Collections;
using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using ZYC.Framework.Abstractions;

namespace ZYC.Framework.Core.Page;

/// <summary>
///     Base class for tab pages: a title header with optional additional header content above the body.
///     The default template lives in Themes/Generic.xaml.
/// </summary>
[ContentProperty(nameof(BodyContent))]
public abstract class PageBase : Control, IDisposable, INotifyPropertyChanged
{
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string),
        typeof(PageBase)
    );

    public static readonly DependencyProperty BodyContentProperty = DependencyProperty.Register(
        nameof(BodyContent), typeof(object),
        typeof(PageBase),
        new PropertyMetadata(null, OnLogicalContentChanged)
    );

    public static readonly DependencyProperty HeaderAdditionContentProperty = DependencyProperty.Register(
        nameof(HeaderAdditionContent), typeof(object),
        typeof(PageBase),
        new PropertyMetadata(null, OnLogicalContentChanged)
    );

    private bool _isLogicalContentLinked;

    static PageBase()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(PageBase),
            new FrameworkPropertyMetadata(typeof(PageBase)));

        // Keep the former UserControl focus defaults so keyboard navigation does not stop on the page itself.
        FocusableProperty.OverrideMetadata(typeof(PageBase),
            new FrameworkPropertyMetadata(false));
        KeyboardNavigation.IsTabStopProperty.OverrideMetadata(typeof(PageBase),
            new FrameworkPropertyMetadata(false));
    }

    protected PageBase()
    {
        // ReSharper disable once VirtualMemberCallInConstructor
        if (!SuppressInitializeComponent)
        {
            ComponentTools.TryCallInitializeComponent(this);
        }

        // ReSharper disable once VirtualMemberCallInConstructor
        this.OnFirstLoaded(InternalOnLoaded)
            .DisposeWith(CompositeDisposable);
    }

    public virtual bool SuppressInitializeComponent => false;


    public object HeaderAdditionContent
    {
        get => GetValue(HeaderAdditionContentProperty);
        set => SetValue(HeaderAdditionContentProperty, value);
    }

    public object BodyContent
    {
        get => GetValue(BodyContentProperty);
        set => SetValue(BodyContentProperty, value);
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    protected CompositeDisposable CompositeDisposable { get; } = new();

    protected override IEnumerator LogicalChildren
    {
        get
        {
            if (!_isLogicalContentLinked)
            {
                yield break;
            }

            // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (HeaderAdditionContent != null)
            {
                yield return HeaderAdditionContent;
            }

            // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (BodyContent != null)
            {
                yield return BodyContent;
            }
        }
    }

    public virtual void Dispose()
    {
        CompositeDisposable.Dispose();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (_isLogicalContentLinked)
        {
            return;
        }

        // Linking is deferred until the template is applied: InitializeComponent runs in the PageBase constructor,
        // so linking earlier would let bindings inside the contents inherit the page DataContext and evaluate
        // before the derived constructor has initialized the members they bind to.
        _isLogicalContentLinked = true;
        AddLogicalChild(HeaderAdditionContent);
        AddLogicalChild(BodyContent);
    }

    private static void OnLogicalContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        // Header and body contents are logical children so that ElementName/FindName inside them resolve in the page scope.
        var page = (PageBase)d;
        if (!page._isLogicalContentLinked)
        {
            return;
        }

        page.RemoveLogicalChild(e.OldValue);
        page.AddLogicalChild(e.NewValue);
    }

    protected virtual void InternalOnLoaded()
    {
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}