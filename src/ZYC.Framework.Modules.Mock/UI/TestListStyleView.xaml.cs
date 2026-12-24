using ZYC.CoreToolkit.Extensions.Autofac.Attributes;

namespace ZYC.Framework.Modules.Mock.UI;

[Register]
internal partial class TestListStyleView
{
    public TestListStyleView()
    {
        InitializeComponent();
    }

    public IReadOnlyList<TestListStyleItem> Items { get; } =
    [
        new("ZYC.Framework", @"C:\src\ZYC.Framework", "1.4.0", "2 minutes ago"),
        new("codex-playground", @"C:\src\codex-playground", "0.9.2", "1 hour ago"),
        new("docs", @"D:\work\docs", "2.0.0", "Yesterday"),
        new("experiments", @"D:\work\experiments", "0.1.0", "3 days ago"),
        new("tools", @"C:\tools", "1.0.3", "Last week"),
        new("a-very-long-directory-name-to-check-text-trimming",
            @"C:\src\nested\folder\a-very-long-directory-name-to-check-text-trimming", "0.0.1", "Last month")
    ];
}
