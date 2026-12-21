using ZYC.MdXaml.Highlighting;
using ZYC.MdXaml.Plugins;

namespace ZYC.MdXaml;

internal class ParseParam
{
    public IBlockParser[] PrimaryBlocks { get; }
    public IBlockParser[] SecondlyBlocks { get; }
    public IInlineParser[] Inlines { get; }
    public bool SupportTextAlignment { get; }
    public bool SupportStrikethrough { set; get; }
    public bool SupportTextileInline { get; set; }
    public InternalHighlightManager HighlightManager { get; }

    public ParseParam(
        IEnumerable<IBlockParser> primary,
        IEnumerable<IBlockParser> secondly,
        IEnumerable<IInlineParser> inlines,
        SyntaxManager syntax,
        InternalHighlightManager highlightManager)
    {

        PrimaryBlocks = primary.ToArray();
        SecondlyBlocks = secondly.ToArray();
        Inlines = inlines.ToArray();
        SupportTextAlignment = syntax.EnableTextAlignment;
        SupportStrikethrough = syntax.EnableStrikethrough;
        SupportTextileInline = syntax.EnableTextileInline;
        HighlightManager = highlightManager;
    }
}
