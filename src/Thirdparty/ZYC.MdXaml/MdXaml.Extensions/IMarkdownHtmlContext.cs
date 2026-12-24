using System.Windows.Documents;
using System.Windows.Input;

namespace ZYC.MdXaml.MdXaml.Extensions;

/// <summary>
///     Optional context your engine can implement to help resolve relative URLs.
/// </summary>
internal interface IMarkdownHtmlContext
{
    Uri? BaseUri { get; }
    bool AllowDataImages { get; } // allow data:image/... for img src
    ICommand? HyperlinkCommand { get; }
    HyperLinkClickCallback? OnHyperLinkClicked { get; }
    bool DisabledContextMenu { get; }
    bool DisabledTag { get; }

    // Builds a block like a fenced code block; null when the engine cannot.
    Block? CreateCodeBlock(string code);
}
