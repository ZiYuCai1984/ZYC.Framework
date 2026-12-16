using Autofac;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.Framework.Abstractions.Tab;
using ZYC.Framework.Core.Tab;
using ZYC.Framework.Modules.Codex.Abstractions;
using ZYC.Framework.Modules.Codex.UI;

namespace ZYC.Framework.Modules.Codex;

[Register]
[ConstantsSource(typeof(CodexModuleConstants))]
internal class CodexHomeTabItem : TabItemInstanceBase<CodexHomeView>
{
    public CodexHomeTabItem(ILifetimeScope lifetimeScope, TabReference tabReference)
        : base(lifetimeScope, tabReference)
    {
    }

    public override bool Localization => false;
}
