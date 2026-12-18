using System.Windows;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads.UI;

[Register]
internal partial class CodexThreadView : IDisposable
{
    public CodexThreadView(
        CodexThreadTabItem codexThreadTabItem,
        CodexThreadListView codexThreadListView,
        CodexThreadPageState codexThreadPageState)
    {
        CodexThreadTabItem = codexThreadTabItem;
        CodexThreadListView = codexThreadListView;
        CodexThreadPageState = codexThreadPageState;

        InitializeComponent();

        ThreadSplitView.LeftContent = CodexThreadListView;
    }

    public CodexThreadTabItem CodexThreadTabItem { get; }

    public CodexThreadPageState CodexThreadPageState { get; }

    private CodexThreadListView CodexThreadListView { get; }

    public void Dispose()
    {
        CodexThreadListView.Dispose();
    }

    private void OnToggleThreadListClick(object sender, RoutedEventArgs e)
    {
        CodexThreadPageState.IsThreadListCollapsed = !CodexThreadPageState.IsThreadListCollapsed;
    }
}
