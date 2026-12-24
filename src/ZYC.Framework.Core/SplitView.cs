using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ZYC.Framework.Core;

/// <summary>
///     Lookless two-pane split control. The default template is defined in Themes/Generic.xaml.
/// </summary>
[TemplatePart(Name = PartRoot, Type = typeof(Grid))]
[TemplatePart(Name = PartLeftPresenter, Type = typeof(ContentPresenter))]
[TemplatePart(Name = PartRightPresenter, Type = typeof(ContentPresenter))]
[TemplatePart(Name = PartSplitter, Type = typeof(GridSplitter))]
[TemplatePart(Name = PartSplitterVisual, Type = typeof(Border))]
public partial class SplitView : Control
{
    private const string PartRoot = "PART_Root";
    private const string PartLeftPresenter = "PART_LeftPresenter";
    private const string PartRightPresenter = "PART_RightPresenter";
    private const string PartSplitter = "PART_Splitter";
    private const string PartSplitterVisual = "PART_SplitterVisual";

    private const double DefaultSplitterHitThickness = 10.0;
    private const double DefaultSplitterThickness = 1.0;
    private const double RatioMin = 0.05;
    private const double RatioMax = 0.95;


    public static readonly DependencyProperty OrientationProperty =
        DependencyProperty.Register(
            nameof(Orientation), typeof(Orientation), typeof(SplitView),
            new PropertyMetadata(Orientation.Horizontal, OnOrientationChanged));

    static SplitView()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(SplitView),
            new FrameworkPropertyMetadata(typeof(SplitView)));

        // Keep the former UserControl focus defaults so keyboard navigation does not stop on the SplitView itself.
        FocusableProperty.OverrideMetadata(typeof(SplitView),
            new FrameworkPropertyMetadata(false));
        KeyboardNavigation.IsTabStopProperty.OverrideMetadata(typeof(SplitView),
            new FrameworkPropertyMetadata(false));
    }

    public SplitView()
    {
        Loaded += OnLoaded;
    }

    private Grid? Root { get; set; }

    private ContentPresenter? LeftPresenter { get; set; }

    private ContentPresenter? RightPresenter { get; set; }

    private GridSplitter? Splitter { get; set; }

    private Border? SplitterVisual { get; set; }

    private ColumnDefinition? ColLeft { get; set; }

    private ColumnDefinition? ColRight { get; set; }

    private RowDefinition? RowBottom { get; set; }

    private RowDefinition? RowTop { get; set; }

    public Orientation Orientation
    {
        get => (Orientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public override void OnApplyTemplate()
    {
        if (Splitter != null)
        {
            Splitter.DragCompleted -= OnSplitterDragCompleted;
            Splitter.PreviewMouseLeftButtonDown -= OnSplitterPreviewMouseLeftButtonDown;
        }

        base.OnApplyTemplate();

        Root = GetTemplateChild(PartRoot) as Grid;
        LeftPresenter = GetTemplateChild(PartLeftPresenter) as ContentPresenter;
        RightPresenter = GetTemplateChild(PartRightPresenter) as ContentPresenter;
        Splitter = GetTemplateChild(PartSplitter) as GridSplitter;
        SplitterVisual = GetTemplateChild(PartSplitterVisual) as Border;

        if (Splitter != null)
        {
            Splitter.DragCompleted += OnSplitterDragCompleted;
            Splitter.PreviewMouseLeftButtonDown += OnSplitterPreviewMouseLeftButtonDown;
        }

        // A collapsed SplitView applies its template after Loaded, so the layout is built here as well.
        BuildLayout();
        ApplyRatio(Ratio);
    }

    protected override IEnumerator LogicalChildren
    {
        get
        {
            if (LeftContent != null)
            {
                yield return LeftContent;
            }

            if (RightContent != null)
            {
                yield return RightContent;
            }
        }
    }

    private static void OnSideContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        // Side contents are logical children so that ElementName/FindName inside them resolve in the outer scope.
        var sv = (SplitView)d;
        sv.RemoveLogicalChild(e.OldValue);
        sv.AddLogicalChild(e.NewValue);
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        BuildLayout();

        if (AutoPersist && !string.IsNullOrEmpty(PersistKey) && TryLoadRatio(out var r))
        {
            Ratio = r;
        }

        UpdateSplitterInteractionState();
        ApplyRatio(Ratio);
    }

    private void BuildLayout()
    {
        if (Root == null || LeftPresenter == null || RightPresenter == null || Splitter == null ||
            SplitterVisual == null)
        {
            return;
        }

        var splitterThickness = GetVisibleSplitterThickness();
        var splitterHitThickness = GetHitSplitterThickness(splitterThickness);
        var splitterHitPadding = (splitterHitThickness - splitterThickness) / 2;

        // A collapsed side takes no space, and the splitter goes with it.
        var collapsedSide = CollapsedSide;
        var minLeftLength = collapsedSide == CollapsedSide.Left ? 0 : MinLeftWidth;
        var minRightLength = collapsedSide == CollapsedSide.Right ? 0 : MinRightWidth;
        var splitterLength = collapsedSide == CollapsedSide.None ? splitterThickness : 0;

        Root.RowDefinitions.Clear();
        Root.ColumnDefinitions.Clear();

        if (Orientation == Orientation.Horizontal)
        {
            var left = new ColumnDefinition { MinWidth = minLeftLength, Width = new GridLength(1, GridUnitType.Star) };
            var mid = new ColumnDefinition { Width = new GridLength(splitterLength, GridUnitType.Pixel) };
            var right = new ColumnDefinition { MinWidth = minRightLength, Width = new GridLength(1, GridUnitType.Star) };

            Root.ColumnDefinitions.Add(left);
            Root.ColumnDefinitions.Add(mid);
            Root.ColumnDefinitions.Add(right);

            Grid.SetColumn(Splitter, 1);
            Grid.SetRow(Splitter, 0);

            Splitter.ResizeDirection = GridResizeDirection.Columns;
            Splitter.HorizontalAlignment = HorizontalAlignment.Stretch;
            Splitter.VerticalAlignment = VerticalAlignment.Stretch;
            Splitter.Margin = new Thickness(-splitterHitPadding, 0, -splitterHitPadding, 0);

            Grid.SetColumn(SplitterVisual, 1);
            Grid.SetRow(SplitterVisual, 0);
            SplitterVisual.HorizontalAlignment = HorizontalAlignment.Center;
            SplitterVisual.VerticalAlignment = VerticalAlignment.Stretch;
            SplitterVisual.Width = splitterThickness;
            SplitterVisual.Height = double.NaN;

            Grid.SetColumn(LeftPresenter, 0);
            Grid.SetRow(LeftPresenter, 0);
            Grid.SetColumn(RightPresenter, 2);
            Grid.SetRow(RightPresenter, 0);
        }
        else
        {
            var top = new RowDefinition { MinHeight = minLeftLength, Height = new GridLength(1, GridUnitType.Star) };
            var middle = new RowDefinition { Height = new GridLength(splitterLength, GridUnitType.Pixel) };
            var bottom = new RowDefinition { MinHeight = minRightLength, Height = new GridLength(1, GridUnitType.Star) };

            Root.RowDefinitions.Add(top);
            Root.RowDefinitions.Add(middle);
            Root.RowDefinitions.Add(bottom);

            Grid.SetRow(Splitter, 1);
            Grid.SetColumn(Splitter, 0);

            Splitter.ResizeDirection = GridResizeDirection.Rows;
            Splitter.HorizontalAlignment = HorizontalAlignment.Stretch;
            Splitter.VerticalAlignment = VerticalAlignment.Stretch;
            Splitter.Margin = new Thickness(0, -splitterHitPadding, 0, -splitterHitPadding);

            Grid.SetRow(SplitterVisual, 1);
            Grid.SetColumn(SplitterVisual, 0);
            SplitterVisual.HorizontalAlignment = HorizontalAlignment.Stretch;
            SplitterVisual.VerticalAlignment = VerticalAlignment.Center;
            SplitterVisual.Width = double.NaN;
            SplitterVisual.Height = splitterThickness;

            Grid.SetRow(LeftPresenter, 0);
            Grid.SetColumn(LeftPresenter, 0);
            Grid.SetRow(RightPresenter, 2);
            Grid.SetColumn(RightPresenter, 0);
        }

        Panel.SetZIndex(Splitter, 10);
        Panel.SetZIndex(SplitterVisual, 11);

        var splitterVisibility = collapsedSide == CollapsedSide.None ? Visibility.Visible : Visibility.Collapsed;
        LeftPresenter.Visibility = collapsedSide == CollapsedSide.Left ? Visibility.Collapsed : Visibility.Visible;
        RightPresenter.Visibility = collapsedSide == CollapsedSide.Right ? Visibility.Collapsed : Visibility.Visible;
        Splitter.Visibility = splitterVisibility;
        SplitterVisual.Visibility = splitterVisibility;

        UpdateSplitterInteractionState();

        ColLeft = Orientation == Orientation.Horizontal ? Root.ColumnDefinitions[0] : null;
        ColRight = Orientation == Orientation.Horizontal ? Root.ColumnDefinitions[2] : null;

        RowTop = Orientation == Orientation.Vertical ? Root.RowDefinitions[0] : null;
        RowBottom = Orientation == Orientation.Vertical ? Root.RowDefinitions[2] : null;
    }

    private static void OnOrientationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SplitView sv && sv.IsLoaded)
        {
            sv.BuildLayout();
            sv.ApplyRatio(sv.Ratio);
        }
    }

    private static void OnCollapsedSideChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SplitView sv && sv.IsLoaded)
        {
            sv.BuildLayout();
            sv.ApplyRatio(sv.Ratio);
        }
    }

    private static void OnRatioChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SplitView sv)
        {
            sv.ApplyRatio((double)e.NewValue);
        }
    }

    private static object CoerceRatioCallback(DependencyObject d, object baseValue)
    {
        return CoerceRatio((double)baseValue);
    }

    private static void OnSplitterMetricsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SplitView sv && sv.IsLoaded)
        {
            sv.BuildLayout();
            sv.ApplyRatio(sv.Ratio);
        }
    }

    private static void OnIsSplitterLockedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SplitView sv)
        {
            sv.UpdateSplitterInteractionState();
        }
    }

    private static void OnIsSplitterLockContextMenuEnabledChanged(DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is SplitView sv)
        {
            sv.UpdateSplitterInteractionState();
        }
    }

    private static double CoerceRatio(double r)
    {
        if (double.IsNaN(r) || double.IsInfinity(r))
        {
            return 0.5;
        }

        if (r < RatioMin)
        {
            return RatioMin;
        }

        if (r > RatioMax)
        {
            return RatioMax;
        }

        return r;
    }

    private static double CoercePositiveThickness(double value, double fallback)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
        {
            return fallback;
        }

        return value;
    }

    private double GetVisibleSplitterThickness()
    {
        return CoercePositiveThickness(SplitterWidth, DefaultSplitterThickness);
    }

    private double GetHitSplitterThickness(double splitterThickness)
    {
        return Math.Max(
            splitterThickness,
            CoercePositiveThickness(SplitterHitThickness, DefaultSplitterHitThickness));
    }

    private Cursor GetSplitterCursor()
    {
        if (IsSplitterLocked)
        {
            return Cursors.No;
        }

        return Orientation == Orientation.Horizontal
            ? Cursors.SizeWE
            : Cursors.SizeNS;
    }

    private void UpdateSplitterInteractionState()
    {
        if (Splitter == null)
        {
            return;
        }

        Splitter.Cursor = GetSplitterCursor();
        Splitter.Focusable = !IsSplitterLocked;
        Splitter.ToolTip = GetSplitterToolTip();
    }

    private string GetSplitterToolTip()
    {
        if (IsSplitterLockContextMenuEnabled)
        {
            return IsSplitterLocked
                ? "Drag locked. Right-click to unlock."
                : "Drag to resize. Right-click to lock.";
        }

        return IsSplitterLocked
            ? "Drag locked."
            : "Drag to resize.";
    }

    private void OnSplitterPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!IsSplitterLocked)
        {
            return;
        }

        e.Handled = true;
    }

    private void ApplyRatio(double ratio)
    {
        // Ratio is kept while a side is collapsed, so expanding restores the previous split.
        var (first, second) = CollapsedSide switch
        {
            CollapsedSide.Left => (new GridLength(0), new GridLength(1, GridUnitType.Star)),
            CollapsedSide.Right => (new GridLength(1, GridUnitType.Star), new GridLength(0)),
            _ => (new GridLength(ratio, GridUnitType.Star), new GridLength(1 - ratio, GridUnitType.Star))
        };

        if (Orientation == Orientation.Horizontal)
        {
            if (ColLeft == null || ColRight == null)
            {
                return;
            }

            ColLeft.Width = first;
            ColRight.Width = second;
        }
        else
        {
            if (RowTop == null || RowBottom == null)
            {
                return;
            }

            RowTop.Height = first;
            RowBottom.Height = second;
        }
    }


    private void OnSplitterDragCompleted(object? sender, DragCompletedEventArgs e)
    {
        if (IsSplitterLocked)
        {
            return;
        }

        if (Orientation == Orientation.Horizontal)
        {
            if (ColLeft == null || ColRight == null)
            {
                return;
            }

            var left = ColLeft.ActualWidth;
            var right = ColRight.ActualWidth;
            var total = left + right;
            if (total > 1)
            {
                Ratio = CoerceRatio(left / total);
                if (AutoPersist && !string.IsNullOrEmpty(PersistKey))
                {
                    SaveRatio(Ratio);
                }
            }
        }
        else
        {
            if (RowTop == null || RowBottom == null)
            {
                return;
            }

            var top = RowTop.ActualHeight;
            var bottom = RowBottom.ActualHeight;
            var total = top + bottom;
            if (total > 1)
            {
                Ratio = CoerceRatio(top / total);
                if (AutoPersist && !string.IsNullOrEmpty(PersistKey))
                {
                    SaveRatio(Ratio);
                }
            }
        }
    }

    private void SaveRatio(double ratio)
    {
        try
        {
            Application.Current.Properties[PersistKey!] = ratio;
        }
        catch
        {
            /* Log as needed. */
        }
    }

    private bool TryLoadRatio(out double ratio)
    {
        ratio = 0.5;
        try
        {
            if (!string.IsNullOrEmpty(PersistKey) &&
                Application.Current.Properties.Contains(PersistKey) &&
                Application.Current.Properties[PersistKey] is double r)
            {
                ratio = CoerceRatio(r);
                return true;
            }
        }
        catch
        {
            /* ignore */
        }

        return false;
    }

    #region Dependency Properties

    public object? LeftContent
    {
        get => GetValue(LeftContentProperty);
        set => SetValue(LeftContentProperty, value);
    }

    public static readonly DependencyProperty LeftContentProperty =
        DependencyProperty.Register(nameof(LeftContent), typeof(object), typeof(SplitView),
            new PropertyMetadata(null, OnSideContentChanged));

    public object? RightContent
    {
        get => GetValue(RightContentProperty);
        set => SetValue(RightContentProperty, value);
    }

    public static readonly DependencyProperty RightContentProperty =
        DependencyProperty.Register(nameof(RightContent), typeof(object), typeof(SplitView),
            new PropertyMetadata(null, OnSideContentChanged));

    public double Ratio
    {
        get => (double)GetValue(RatioProperty);
        set => SetValue(RatioProperty, CoerceRatio(value)); // Clamp locally first, then enter the DP pipeline.
    }

    public static readonly DependencyProperty RatioProperty =
        DependencyProperty.Register(nameof(Ratio), typeof(double), typeof(SplitView),
            new FrameworkPropertyMetadata(0.5,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnRatioChanged, CoerceRatioCallback));

    public double SplitterWidth
    {
        get => (double)GetValue(SplitterWidthProperty);
        set => SetValue(SplitterWidthProperty, value);
    }

    public static readonly DependencyProperty SplitterWidthProperty =
        DependencyProperty.Register(nameof(SplitterWidth), typeof(double), typeof(SplitView),
            new PropertyMetadata(DefaultSplitterThickness, OnSplitterMetricsChanged));

    public double SplitterHitThickness
    {
        get => (double)GetValue(SplitterHitThicknessProperty);
        set => SetValue(SplitterHitThicknessProperty, value);
    }

    public static readonly DependencyProperty SplitterHitThicknessProperty =
        DependencyProperty.Register(nameof(SplitterHitThickness), typeof(double), typeof(SplitView),
            new PropertyMetadata(DefaultSplitterHitThickness, OnSplitterMetricsChanged));

    public bool IsSplitterLocked
    {
        get => (bool)GetValue(IsSplitterLockedProperty);
        set => SetValue(IsSplitterLockedProperty, value);
    }

    public static readonly DependencyProperty IsSplitterLockedProperty =
        DependencyProperty.Register(nameof(IsSplitterLocked), typeof(bool), typeof(SplitView),
            new FrameworkPropertyMetadata(false,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnIsSplitterLockedChanged));

    public bool IsSplitterLockContextMenuEnabled
    {
        get => (bool)GetValue(IsSplitterLockContextMenuEnabledProperty);
        set => SetValue(IsSplitterLockContextMenuEnabledProperty, value);
    }

    public static readonly DependencyProperty IsSplitterLockContextMenuEnabledProperty =
        DependencyProperty.Register(nameof(IsSplitterLockContextMenuEnabled), typeof(bool), typeof(SplitView),
            new PropertyMetadata(true, OnIsSplitterLockContextMenuEnabledChanged));

    /// <summary>
    ///     Hides one side and the splitter, giving the other side all the space.
    ///     <see cref="Ratio" /> is kept, so expanding restores the previous split.
    /// </summary>
    public CollapsedSide CollapsedSide
    {
        get => (CollapsedSide)GetValue(CollapsedSideProperty);
        set => SetValue(CollapsedSideProperty, value);
    }

    public static readonly DependencyProperty CollapsedSideProperty =
        DependencyProperty.Register(nameof(CollapsedSide), typeof(CollapsedSide), typeof(SplitView),
            new PropertyMetadata(CollapsedSide.None, OnCollapsedSideChanged));

    public double MinLeftWidth
    {
        get => (double)GetValue(MinLeftWidthProperty);
        set => SetValue(MinLeftWidthProperty, value);
    }

    public static readonly DependencyProperty MinLeftWidthProperty =
        DependencyProperty.Register(nameof(MinLeftWidth), typeof(double), typeof(SplitView),
            new PropertyMetadata(120.0));

    public double MinRightWidth
    {
        get => (double)GetValue(MinRightWidthProperty);
        set => SetValue(MinRightWidthProperty, value);
    }

    public static readonly DependencyProperty MinRightWidthProperty =
        DependencyProperty.Register(nameof(MinRightWidth), typeof(double), typeof(SplitView),
            new PropertyMetadata(120.0));

    public string? PersistKey
    {
        get => (string?)GetValue(PersistKeyProperty);
        set => SetValue(PersistKeyProperty, value);
    }

    public static readonly DependencyProperty PersistKeyProperty =
        DependencyProperty.Register(nameof(PersistKey), typeof(string), typeof(SplitView),
            new PropertyMetadata(null));

    public bool AutoPersist
    {
        get => (bool)GetValue(AutoPersistProperty);
        set => SetValue(AutoPersistProperty, value);
    }

    public static readonly DependencyProperty AutoPersistProperty =
        DependencyProperty.Register(nameof(AutoPersist), typeof(bool), typeof(SplitView),
            new PropertyMetadata(true));

    #endregion
}