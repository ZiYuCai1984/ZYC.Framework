using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;

namespace ZYC.MdXaml;

public partial class Markdown
{
    // `alphabet order` and `roman number` must start 'a.'～'c.' and 'i,'～'iii,'.
    // This restrict is avoid to treat "Yes," as list marker.
    private const string _extFirstListMaker = @"(?:[*+=-]|\d+[.]|[a-c][.]|[i]{1,3}[,]|[A-C][.]|[I]{1,3}[,])";
    private const string _extSubseqListMaker = @"(?:[*+=-]|\d+[.]|[a-c][.]|[cdilmvx]+[,]|[A-C][.]|[CDILMVX]+[,])";

    private const string _commonListMaker = @"(?:[*+-]|\d+[.])";

    //private const string _markerUL = @"[*+=-]";
    //private const string _markerOL = @"\d+[.]|\p{L}+[.,]";

    // Unordered List
    private const string _markerUL_Disc = @"[*]";
    private const string _markerUL_Box = @"[+]";
    private const string _markerUL_Circle = @"[-]";
    private const string _markerUL_Square = @"[=]";

    private static readonly Regex _startsWith_markerUL_Disc = new("\\A" + _markerUL_Disc, RegexOptions.Compiled);
    private static readonly Regex _startsWith_markerUL_Box = new("\\A" + _markerUL_Box, RegexOptions.Compiled);
    private static readonly Regex _startsWith_markerUL_Circle = new("\\A" + _markerUL_Circle, RegexOptions.Compiled);
    private static readonly Regex _startsWith_markerUL_Square = new("\\A" + _markerUL_Square, RegexOptions.Compiled);

    // Ordered List
    private const string _markerOL_Number = @"\d+[.]";
    private const string _markerOL_LetterLower = @"[a-c][.]";
    private const string _markerOL_LetterUpper = @"[A-C][.]";
    private const string _markerOL_RomanLower = @"[cdilmvx]+[,]";
    private const string _markerOL_RomanUpper = @"[CDILMVX]+[,]";

    private static readonly Regex _startsWith_markerOL_Number = new("\\A" + _markerOL_Number, RegexOptions.Compiled);
    private static readonly Regex _startsWith_markerOL_LetterLower = new("\\A" + _markerOL_LetterLower, RegexOptions.Compiled);
    private static readonly Regex _startsWith_markerOL_LetterUpper = new("\\A" + _markerOL_LetterUpper, RegexOptions.Compiled);
    private static readonly Regex _startsWith_markerOL_RomanLower = new("\\A" + _markerOL_RomanLower, RegexOptions.Compiled);
    private static readonly Regex _startsWith_markerOL_RomanUpper = new("\\A" + _markerOL_RomanUpper, RegexOptions.Compiled);

    /// <summary>
    /// Maximum number of levels a single list can have.
    /// In other words, _listDepth - 1 is the maximum number of nested lists.
    /// </summary>
    private const int _listDepth = 4;

    private static readonly string _wholeListFormat = @"
            ^
            (?<whltxt>                      # whole list
              (?<mkr_i>                     # list marker with indent
                (?![ ]{{0,3}}(?<hrm>[-=*_])([ ]{{0,2}}\k<hrm>){{2,}}[ ]*\n)
                (?<idt>[ ]{{0,{2}}})
                (?<mkr>{0})                 # first list item marker
                [ ]+
              )
              (?s:.+?)
              (                             # $4
                  \z
                |
                  \n{{2,}}
                  (?=\S)
                  (?!                       # Negative lookahead for another list item marker
                    [ ]*
                    {1}[ ]+
                  )
              )
            )";

    private static readonly Regex _startNoIndentRule = new(@"\A[ ]{0,2}(?<hrm>[-=*_])([ ]{0,2}\k<hrm>){2,}[ ]*$",
        RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    private static readonly Regex _startQuoteOrHeader = new(@"\A(\#{1,6}[ ]|>|```)", RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);


    private static readonly Regex _startNoIndentCommonSublistMarker = new(@"\A" + _commonListMaker, RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    private static readonly Regex _commonListNested = new(
        String.Format(_wholeListFormat, _commonListMaker, _commonListMaker, _listDepth - 1),
        RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);


    private static readonly Regex _startNoIndentExtSublistMarker = new(@"\A" + _extSubseqListMaker, RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    private static readonly Regex _extListNested = new(
        String.Format(_wholeListFormat, _extFirstListMaker, _extSubseqListMaker, _listDepth - 1),
        RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);


    private IEnumerable<Block> ExtListEvaluator(Match match)
        => ListEvaluator(match, _startNoIndentExtSublistMarker);

    private IEnumerable<Block> CommonListEvaluator(Match match)
        => ListEvaluator(match, _startNoIndentCommonSublistMarker);

    private IEnumerable<Block> ListEvaluator(Match match, Regex sublistMarker)
    {
        // Check text marker style.
        var markerDetect = GetTextMarkerStyle(match.Groups["mkr"].Value);
        TextMarkerStyle textMarker = markerDetect.Item1;
        string markerPattern = markerDetect.Item2;
        Regex markerRegex = markerDetect.Item3;
        int indentAppending = markerDetect.Item4;

        // count indent from first marker with indent
        int countIndent = TextUtil.CountIndent(match.Groups["mkr_i"].Value);

        // whole list
        string[] whileListLins = match.Groups["whltxt"].Value.Split('\n');

        // collect detendentable line
        var listBulder = new StringBuilder();
        var outerListBuildre = new StringBuilder();
        var isInOuterList = false;
        foreach (var line in whileListLins)
        {
            if (!isInOuterList)
            {
                if (String.IsNullOrEmpty(line))
                {
                    listBulder.Append('\n');
                }
                else if (TextUtil.TryDetendLine(line, countIndent, out var stripedLine))
                {
                    // is it horizontal line?
                    if (_startNoIndentRule.IsMatch(stripedLine))
                    {
                        isInOuterList = true;
                    }
                    // is it header or blockquote?
                    else if (_startQuoteOrHeader.IsMatch(stripedLine))
                    {
                        isInOuterList = true;
                    }
                    // is it had list marker?
                    else if (sublistMarker.IsMatch(stripedLine))
                    {
                        // is it same marker as now processed?
                        if (markerRegex.IsMatch(stripedLine))
                        {
                            listBulder.Append(stripedLine).Append('\n');
                        }
                        else isInOuterList = true;
                    }
                    else
                    {
                        var detentedline = TextUtil.DetentLineBestEffort(stripedLine, indentAppending);
                        listBulder.Append(detentedline).Append('\n');
                    }
                }
                else isInOuterList = true;
            }

            if (isInOuterList)
            {
                outerListBuildre.Append(line).Append('\n');
            }
        }

        string list = listBulder.ToString();

        var resultList = Create<List, ListItem>(ProcessListItems(list, markerPattern));

        resultList.MarkerStyle = textMarker;

        yield return resultList;

        if (outerListBuildre.Length != 0)
        {
            foreach (var ctrl in PrivateRunBlockGamut(outerListBuildre.ToString(), ParseParam.SupportTextAlignment))
                yield return ctrl;
        }
    }

    /// <summary>
    /// Process the contents of a single ordered or unordered list, splitting it
    /// into individual list items.
    /// </summary>
    private IEnumerable<ListItem> ProcessListItems(string list, string marker)
    {
        // The listLevel global keeps track of when we're inside a list.
        // Each time we enter a list, we increment it; when we leave a list,
        // we decrement. If it's zero, we're not in a list anymore.

        // We do this because when we're not inside a list, we want to treat
        // something like this:

        //    I recommend upgrading to version
        //    8. Oops, now this line is treated
        //    as a sub-list.

        // As a single paragraph, despite the fact that the second line starts
        // with a digit-period-space sequence.

        // Whereas when we're inside a list (or sub-list), that line will be
        // treated as the start of a sub-list. What a kludge, huh? This is
        // an aspect of Markdown's syntax that's hard to parse perfectly
        // without resorting to mind-reading. Perhaps the solution is to
        // change the syntax rules such that sub-lists must start with a
        // starting cardinal number; e.g. "1." or "a.".


        // Trim trailing blank lines:
        list = Regex.Replace(list, @"\n{2,}\z", "\n");

        string pattern = string.Format(
            @"(\n)?                  # leading line = $1
            (^[ ]*)                    # leading whitespace = $2
            ({0}) [ ]+                 # list marker = $3
            ((?s:.+?)                  # list item text = $4
            (\n{{1,2}}))      
            (?= \n* (\z | \2 ({0}) [ ]+))", marker);

        var regex = new Regex(pattern, RegexOptions.IgnorePatternWhitespace | RegexOptions.Multiline);
        var matches = regex.Matches(list);
        foreach (var m in matches.Cast<Match>())
        {
            yield return ListItemEvaluator(m);
        }
    }

    private ListItem ListItemEvaluator(Match match)
    {
        string item = match.Groups[4].Value;
        string leadingLine = match.Groups[1].Value;

        if (!String.IsNullOrEmpty(leadingLine) || Regex.IsMatch(item, @"\n{2,}"))
            // we could correct any bad indentation here..
            return Create<ListItem, Block>(PrivateRunBlockGamut(item, false));
        else
        {
            // recursion for sub-lists
            return Create<ListItem, Block>(PrivateRunBlockGamut(item, false));
        }
    }

    /// <summary>
    /// Get the text marker style based on a specific regex.
    /// </summary>
    /// <param name="markerText">list maker (eg. * + 1. a. </param>
    /// <returns>
    ///     1; return Type. 
    ///     2: match regex pattern
    ///     3: char length of listmaker
    /// </returns>
    private static Tuple<TextMarkerStyle, string, Regex, int> GetTextMarkerStyle(string markerText)
    {
        if (Regex.IsMatch(markerText, _markerUL_Disc))
        {
            return Tuple.Create(TextMarkerStyle.Disc, _markerUL_Disc, _startsWith_markerUL_Disc, 2);
        }
        else if (Regex.IsMatch(markerText, _markerUL_Box))
        {
            return Tuple.Create(TextMarkerStyle.Box, _markerUL_Box, _startsWith_markerUL_Box, 2);
        }
        else if (Regex.IsMatch(markerText, _markerUL_Circle))
        {
            return Tuple.Create(TextMarkerStyle.Circle, _markerUL_Circle, _startsWith_markerUL_Circle, 2);
        }
        else if (Regex.IsMatch(markerText, _markerUL_Square))
        {
            return Tuple.Create(TextMarkerStyle.Square, _markerUL_Square, _startsWith_markerUL_Square, 2);
        }
        else if (Regex.IsMatch(markerText, _markerOL_Number))
        {
            return Tuple.Create(TextMarkerStyle.Decimal, _markerOL_Number, _startsWith_markerOL_Number, 3);
        }
        else if (Regex.IsMatch(markerText, _markerOL_LetterLower))
        {
            return Tuple.Create(TextMarkerStyle.LowerLatin, _markerOL_LetterLower, _startsWith_markerOL_LetterLower, 3);
        }
        else if (Regex.IsMatch(markerText, _markerOL_LetterUpper))
        {
            return Tuple.Create(TextMarkerStyle.UpperLatin, _markerOL_LetterUpper, _startsWith_markerOL_LetterUpper, 3);
        }
        else if (Regex.IsMatch(markerText, _markerOL_RomanLower))
        {
            return Tuple.Create(TextMarkerStyle.LowerRoman, _markerOL_RomanLower, _startsWith_markerOL_RomanLower, 3);
        }
        else if (Regex.IsMatch(markerText, _markerOL_RomanUpper))
        {
            return Tuple.Create(TextMarkerStyle.UpperRoman, _markerOL_RomanUpper, _startsWith_markerOL_RomanUpper, 3);
        }

        throw new InvalidOperationException("sorry library manager forget to modify about listmerker.");
    }
}
