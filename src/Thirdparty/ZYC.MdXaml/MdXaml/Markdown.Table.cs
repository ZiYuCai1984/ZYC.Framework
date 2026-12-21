using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;

#pragma warning disable IDE0056
#pragma warning disable IDE0057

namespace ZYC.MdXaml;

public partial class Markdown
{
    private static readonly Regex _table = new(@"
            (                               # whole table
                [ \n]*
                (?<hdr>                     # table header
                    ([^\n\|]*\|[^\n]+)
                )
                [ ]*\n[ ]*
                (?<col>                     # column style
                    \|?([ ]*:?-+:?[ ]*(\||$))+
                )
                (?<row>                     # table row
                    (
                        [ ]*\n[ ]*
                        ([^\n\|]*\|[^\n]+)
                    )+
                )
            )",
        RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled | RegexOptions.ExplicitCapture);

    private Block TableEvalutor(Match match)
    {
        var headerTxt = match.Groups["hdr"].Value.Trim();
        var styleTxt = match.Groups["col"].Value.Trim();
        var rowTxt = match.Groups["row"].Value.Trim();

        static string ExtractCoverBar(string txt)
        {
            if (txt[0] == '|')
                txt = txt.Substring(1);

            if (String.IsNullOrEmpty(txt))
                return txt;

            if (txt[txt.Length - 1] == '|')
                txt = txt.Substring(0, txt.Length - 1);

            return txt;
        }

        // split columns by '|' but ignore '\|'
        static string[] SplitColumns(string text)
        {
            text = ExtractCoverBar(text);

            text = text.Replace("\\|", "" + (char)5);

            var columns = text.Split('|').Select(x => x.Replace((char)5, '|'))
                .ToArray();

            return columns;
        }

        var mdtable = new MdTable(
            SplitColumns(headerTxt),
            SplitColumns(styleTxt).Select(txt => txt.Trim()).ToArray(),
            rowTxt.Split('\n').Select(ritm =>
            {
                var trimRitm = ritm.Trim();
                return SplitColumns(trimRitm);
            }).ToList());

        // table
        var table = new Table();
        if (TableStyle is not null)
        {
            table.Style = TableStyle;
        }

        // table columns
        while (table.Columns.Count < mdtable.ColCount)
            table.Columns.Add(new TableColumn());

        // table header
        var tableHeaderRG = new TableRowGroup();
        if (TableHeaderStyle is not null)
        {
            tableHeaderRG.Style = TableHeaderStyle;
        }
        if (!DisabledTag)
        {
            tableHeaderRG.Tag = TagTableHeader;
        }

        var tableHeader = CreateTableRow(mdtable.Header);
        tableHeaderRG.Rows.Add(tableHeader);
        table.RowGroups.Add(tableHeaderRG);

        // row
        var tableBodyRG = new TableRowGroup();
        if (TableBodyStyle is not null)
        {
            tableBodyRG.Style = TableBodyStyle;
        }
        if (!DisabledTag)
        {
            tableBodyRG.Tag = TagTableBody;
        }

        foreach (int rowIdx in Enumerable.Range(0, mdtable.Details.Count))
        {
            var tableBody = CreateTableRow(mdtable.Details[rowIdx]);
            if (!DisabledTag)
            {
                tableBody.Tag = (rowIdx & 1) == 0 ? TagOddTableRow : TagEvenTableRow;
            }

            tableBodyRG.Rows.Add(tableBody);
        }
        table.RowGroups.Add(tableBodyRG);

        return table;
    }

    private TableRow CreateTableRow(IList<MdTableCell> mdcells)
    {
        var tableRow = new TableRow();

        foreach (var mdcell in mdcells)
        {
            TableCell cell = mdcell.Text is null ?
                new TableCell() :
                new TableCell(Create<Paragraph, Inline>(PrivateRunSpanGamut(mdcell.Text)));

            if (mdcell.Horizontal.HasValue)
                cell.TextAlignment = mdcell.Horizontal.Value;

            if (mdcell.RowSpan != 1)
                cell.RowSpan = mdcell.RowSpan;

            if (mdcell.ColSpan != 1)
                cell.ColumnSpan = mdcell.ColSpan;

            tableRow.Cells.Add(cell);
        }

        return tableRow;
    }
}
