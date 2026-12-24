using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace ZYC.MdXaml;

public partial class Markdown
{
    private static readonly Regex _horizontalRules = new(@"
                ^[ ]{0,3}                   # Leading space
                    ([-=*_])                # $1: First marker ([markers])
                    (?>                     # Repeated marker group
                        [ ]{0,2}            # Zero, one, or two spaces.
                        \1                  # Marker character
                    ){2,}                   # Group repeated at least twice
                    [ ]*                    # Trailing spaces
                    \n                      # End of line.
                ", RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    private static readonly Regex _horizontalCommonRules = new(@"
                ^[ ]{0,3}                   # Leading space
                    ([-*_])                 # $1: First marker ([markers])
                    (?>                     # Repeated marker group
                        [ ]{0,2}            # Zero, one, or two spaces.
                        \1                  # Marker character
                    ){2,}                   # Group repeated at least twice
                    [ ]*                    # Trailing spaces
                    \n                      # End of line.
                ", RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    /// <summary>
    /// Turn Markdown horizontal rules into HTML hr tags
    /// </summary>
    /// <remarks>
    /// ***  
    /// * * *  
    /// ---
    /// - - -
    /// </remarks>
    private Block RuleEvaluator(Match match)
    {
        switch (match.Groups[1].Value)
        {
            default:
            case "-":
                {
                    var sep = new Separator();
                    if (SeparatorStyle is not null)
                        sep.Style = SeparatorStyle;

                    var container = new BlockUIContainer(sep);
                    if (!DisabledTag)
                    {
                        container.Tag = TagRuleSingle;
                    }
                    return container;
                }

            case "=":
                {
                    var stackPanel = new StackPanel();
                    for (int i = 0; i < 2; i++)
                    {
                        var sep = new Separator();
                        if (SeparatorStyle is not null)
                            sep.Style = SeparatorStyle;

                        stackPanel.Children.Add(sep);
                    }

                    var container = new BlockUIContainer(stackPanel);
                    if (!DisabledTag)
                    {
                        container.Tag = TagRuleDouble;
                    }
                    return container;
                }

            case "*":
                {
                    var stackPanel = new StackPanel();
                    for (int i = 0; i < 2; i++)
                    {
                        var sep = new Separator()
                        {
                            Margin = new Thickness(0)
                        };

                        if (SeparatorStyle is not null)
                            sep.Style = SeparatorStyle;

                        stackPanel.Children.Add(sep);
                    }

                    var container = new BlockUIContainer(stackPanel);
                    if (!DisabledTag)
                    {
                        container.Tag = TagRuleBold;
                    }
                    return container;
                }

            case "_":
                {
                    var stackPanel = new StackPanel();
                    for (int i = 0; i < 2; i++)
                    {
                        var sep = new Separator()
                        {
                            Margin = new Thickness(0)
                        };

                        if (SeparatorStyle is not null)
                            sep.Style = SeparatorStyle;

                        stackPanel.Children.Add(sep);
                    }

                    var sepLst = new Separator();
                    if (SeparatorStyle is not null)
                        sepLst.Style = SeparatorStyle;

                    stackPanel.Children.Add(sepLst);

                    var container = new BlockUIContainer(stackPanel);
                    if (!DisabledTag)
                    {
                        container.Tag = TagRuleBoldWithSingle;
                    }
                    return container;
                }
        }
    }

    private Block RuleCommonEvaluator(Match match)
    {
        var sep = new Separator();
        if (SeparatorStyle is not null)
            sep.Style = SeparatorStyle;

        var container = new BlockUIContainer(sep);
        if (!DisabledTag)
        {
            container.Tag = TagRuleSingle;
        }
        return container;
    }
}
