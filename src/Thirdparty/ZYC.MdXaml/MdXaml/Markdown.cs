using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using ZYC.MdXaml.Highlighting;
using ZYC.MdXaml.Plugins;

#pragma warning disable IDE0056
#pragma warning disable IDE0057

namespace ZYC.MdXaml;

public partial class Markdown : DependencyObject, IMarkdown, IUriContext
{
    #region const
    /// <summary>
    /// maximum nested depth of [] and () supported by the transform; implementation detail
    /// </summary>
    private const int _nestDepth = 6;

    private const string TagHeading1 = "Heading1";
    private const string TagHeading2 = "Heading2";
    private const string TagHeading3 = "Heading3";
    private const string TagHeading4 = "Heading4";
    private const string TagHeading5 = "Heading5";
    private const string TagHeading6 = "Heading6";
    internal const string TagCode = "CodeSpan";
    private const string TagCodeBlock = "CodeBlock";
    private const string TagBlockquote = "Blockquote";
    private const string TagNote = "Note";
    private const string TagTableHeader = "TableHeader";
    private const string TagTableBody = "TableBody";
    private const string TagOddTableRow = "OddTableRow";
    private const string TagEvenTableRow = "EvenTableRow";

    private const string TagBoldSpan = "Bold";
    private const string TagItalicSpan = "Italic";
    private const string TagStrikethroughSpan = "Strikethrough";
    private const string TagUnderlineSpan = "Underline";

    private const string TagRuleSingle = "RuleSingle";
    private const string TagRuleDouble = "RuleDouble";
    private const string TagRuleBold = "RuleBold";
    private const string TagRuleBoldWithSingle = "RuleBoldWithSingle";

    #endregion

    /// <summary>
    /// when true, bold and italic require non-word characters on either side  
    /// WARNING: this is a significant deviation from the markdown spec
    /// </summary>
    public bool StrictBoldItalic { get; set; }

    public bool DisabledTag { get; set; }

    public bool DisabledTootip { get; set; }

    public bool DisabledLazyLoad { get; set; }

    public bool DisabledContextMenu { get; set; }

    public string? AssetPathRoot { get; set; }

    public ICommand? HyperlinkCommand { get; set; }

    public HyperLinkClickCallback? OnHyperLinkClicked { get; set; }

    public Uri? BaseUri { get; set; }

    private MdXamlPlugins? _plugins;
    public virtual MdXamlPlugins? Plugins
    {
        get => _plugins;
        set
        {
            if (_plugins == value)
                return;

            if (_plugins is not null)
                _plugins.Updated -= PluginUpdated;

            _plugins = value ?? MdXamlPlugins.Default;
            _plugins.Updated += PluginUpdated;
            PluginUpdated();
        }
    }

    private ParseParam ParseParam { get; set; }

    private ImageLoaderManager LoaderManager { get; }

    #region dependencyobject property

    // Using a DependencyProperty as the backing store for DocumentStyle.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty DocumentStyleProperty =
        DependencyProperty.Register(nameof(DocumentStyle), typeof(Style), typeof(Markdown), new PropertyMetadata(null));

    /// <summary>
    /// top-level flow document style
    /// </summary>
    public Style? DocumentStyle
    {
        get { return (Style)GetValue(DocumentStyleProperty); }
        set { SetValue(DocumentStyleProperty, value); }
    }

    #endregion

    #region legacy property

    public Style? Heading1Style { get; set; }
    public Style? Heading2Style { get; set; }
    public Style? Heading3Style { get; set; }
    public Style? Heading4Style { get; set; }
    public Style? Heading5Style { get; set; }
    public Style? Heading6Style { get; set; }
    public Style? NormalParagraphStyle { get; set; }
    public Style? CodeStyle { get; set; }
    public Style? CodeBlockStyle { get; set; }
    public Style? BlockquoteStyle { get; set; }
    public Style? LinkStyle { get; set; }
    public Style? ImageStyle { get; set; }
    public Style? SeparatorStyle { get; set; }
    public Style? TableStyle { get; set; }
    public Style? TableHeaderStyle { get; set; }
    public Style? TableBodyStyle { get; set; }
    public Style? NoteStyle { get; set; }

    #endregion

    public Markdown()
    {
        HyperlinkCommand = NavigationCommands.GoToPage;
        AssetPathRoot = Environment.CurrentDirectory;
        LoaderManager = new();
        Plugins = MdXamlPlugins.Default;
    }

    public FlowDocument Transform(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        text = TextUtil.Normalize(text);
        var document = Create<FlowDocument, Block>(PrivateRunBlockGamut(text, ParseParam.SupportTextAlignment));

        document.SetBinding(FlowDocument.StyleProperty, new Binding(DocumentStyleProperty.Name) { Source = this });

        return document;
    }

    private void PluginUpdated()
    {
        var topBlocks = new List<IBlockParser>();
        var subBlocks = new List<IBlockParser>();
        var inlines = new List<IInlineParser>();

        // top-level block parser

        if (_plugins.Syntax.EnableListMarkerExt)
        {
            topBlocks.Add(SimpleBlockParser.New(_extListNested, ExtListEvaluator));
        }
        else
        {
            topBlocks.Add(SimpleBlockParser.New(_commonListNested, CommonListEvaluator));
        }

        topBlocks.Add(SimpleBlockParser.New(_codeBlockFirst, CodeBlocksWithLangEvaluator));

        // sub-level block parser

        subBlocks.Add(SimpleBlockParser.New(_blockquoteFirst, BlockquotesEvaluator));
        subBlocks.Add(SimpleBlockParser.New(_headerSetext, SetextHeaderEvaluator));
        subBlocks.Add(SimpleBlockParser.New(_headerAtx, AtxHeaderEvaluator));

        if (_plugins.Syntax.EnableRuleExt)
        {
            subBlocks.Add(SimpleBlockParser.New(_horizontalRules, RuleEvaluator));
        }
        else
        {
            subBlocks.Add(SimpleBlockParser.New(_horizontalCommonRules, RuleCommonEvaluator));
        }

        if (_plugins.Syntax.EnableTableBlock)
        {
            subBlocks.Add(SimpleBlockParser.New(_table, TableEvalutor));
        }
        if (_plugins.Syntax.EnableNoteBlock)
        {
            subBlocks.Add(SimpleBlockParser.New(_note, NoteEvaluator));
        }
        subBlocks.Add(SimpleBlockParser.New(_indentCodeBlock, CodeBlocksWithoutLangEvaluator));

        // inline parser

        inlines.Add(SimpleInlineParser.New(_codeSpan, CodeSpanEvaluator));

        if (_plugins.Syntax.EnableImageResizeExt)
        {
            inlines.Add(SimpleInlineParser.New(_resizeImage, ImageWithSizeEvaluator));
        }
        inlines.Add(SimpleInlineParser.New(_imageOrHrefInline, ImageOrHrefInlineEvaluator));

        if (StrictBoldItalic)
        {
            inlines.Add(SimpleInlineParser.New(_strictBold, BoldEvaluator));
            inlines.Add(SimpleInlineParser.New(_strictItalic, ItalicEvaluator));

            if (_plugins.Syntax.EnableStrikethrough)
                inlines.Add(SimpleInlineParser.New(_strikethrough, StrikethroughEvaluator));
        }

        topBlocks.AddRange(_plugins.TopBlock);
        subBlocks.AddRange(_plugins.Block);
        inlines.AddRange(_plugins.Inline);

        var manager = new InternalHighlightManager();
        foreach (var def in _plugins.Highlights)
            manager.Register(def);

        ParseParam = new ParseParam(topBlocks, subBlocks, inlines, _plugins.Syntax, manager);
        LoaderManager.Restructure(_plugins);
    }

    /// <summary>
    /// Perform transformations that form block-level tags like paragraphs, headers, and list items.
    /// </summary>
    public IEnumerable<Block> RunBlockGamut(string text, bool supportTextAlignment)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        return PrivateRunBlockGamut(text, supportTextAlignment);
    }
    /// <summary>
    /// Perform transformations that occur *within* block-level tags like paragraphs, headers, and list items.
    /// </summary>
    public IEnumerable<Inline> RunSpanGamut(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        return PrivateRunSpanGamut(text);
    }

    private IEnumerable<Block> PrivateRunBlockGamut(string text, bool supportTextAlignment)
    {
        var index = 0;
        var length = text.Length;
        var rtn = new List<Block>();

        var candidates = new List<Candidate>();

        while (true)
        {
            candidates.Clear();

            foreach (var parser in ParseParam.PrimaryBlocks)
            {
                var match = parser.FirstMatchPattern.Match(text, index, length);
                if (match.Success) candidates.Add(new Candidate(match, parser));
            }

            if (candidates.Count == 0) break;

            candidates.Sort();

            int bestBegin = 0;
            int bestEnd = 0;
            IEnumerable<Block>? result = null;

            foreach (var c in candidates)
            {
                result = c.Parser.Parse(text, c.Match, supportTextAlignment, this, out bestBegin, out bestEnd);
                if (result is not null) break;
            }

            if (result is null) break;

            if (bestBegin > index)
            {
                RunBlockRest(text, index, bestBegin - index, supportTextAlignment, ParseParam.SecondlyBlocks, 0, rtn);
            }

            rtn.AddRange(result);

            length -= bestEnd - index;
            index = bestEnd;
        }

        if (index < text.Length)
        {
            RunBlockRest(text, index, text.Length - index, supportTextAlignment, ParseParam.SecondlyBlocks, 0, rtn);
        }

        return rtn;
    }

    private void RunBlockRest(
        string text, int index, int length,
        bool supportTextAlignment,
        IBlockParser[] parsers, int parserStart,
        List<Block> outto)
    {
        for (; parserStart < parsers.Length; ++parserStart)
        {
            var parser = parsers[parserStart];

            for (; ; )
            {
                var match = parser.FirstMatchPattern.Match(text, index, length);
                if (!match.Success) break;

                var rslt = parser.Parse(text, match, supportTextAlignment, this, out int parseBegin, out int parserEnd);
                if (rslt is null) break;

                if (parseBegin > index)
                {
                    RunBlockRest(text, index, parseBegin - index, supportTextAlignment, parsers, parserStart + 1, outto);
                }
                outto.AddRange(rslt);

                length -= parserEnd - index;
                index = parserEnd;
            }

            if (length == 0) break;
        }

        if (length != 0)
        {
            outto.AddRange(FormParagraphs(text.Substring(index, length), supportTextAlignment));
        }
    }

    private IEnumerable<Inline> PrivateRunSpanGamut(string text)
    {
        var rtn = new List<Inline>();

        if (StrictBoldItalic)
        {
            RunSpanRest(text, 0, text.Length, ParseParam.Inlines, 0,
                parsed => rtn.AddRange(parsed),
                rest => rtn.AddRange(DoText(rest)));
        }
        else if (ContainsInlinePlaceholder(text))
        {
            // Decoration content cut from a template; the enclosing call already ran the parsers on it.
            rtn.AddRange(DoTextDecorations(text, ResolveInlinePlaceholders));
        }
        else
        {
            RunSpanWithDecorations(text, rtn);
        }

        return rtn;
    }

    /// <summary>
    /// Perform transformations that occur *within* block-level tags like paragraphs, headers, and list items.
    /// </summary>
    private void RunSpanRest(
        string text, int index, int length,
        IInlineParser[] parsers, int parserStart,
        Action<IEnumerable<Inline>> onParsed,
        Action<string> onText)
    {
        for (; parserStart < parsers.Length; ++parserStart)
        {
            var parser = parsers[parserStart];

            for (; ; )
            {
                var match = parser.FirstMatchPattern.Match(text, index, length);
                if (!match.Success) break;

                var rslt = parser.Parse(text, match, this, out int parseBegin, out int parserEnd);
                if (rslt is null) break;

                if (parseBegin > index)
                {
                    RunSpanRest(text, index, parseBegin - index, parsers, parserStart + 1, onParsed, onText);
                }
                onParsed(rslt);

                length -= parserEnd - index;
                index = parserEnd;
            }

            if (length == 0) break;
        }

        if (length != 0)
        {
            onText(text.Substring(index, length));
        }
    }

    #region helper - parse

    private static TResult Create<TResult, TContent>(IEnumerable<TContent> content)
        where TResult : IAddChild, new()
    {
        var result = new TResult();
        foreach (var c in content)
        {
            result.AddChild(c);
        }

        return result;
    }

    #endregion
}
