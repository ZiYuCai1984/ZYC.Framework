using System.Text.RegularExpressions;
using ZYC.MdXaml.Plugins;

namespace ZYC.MdXaml;

internal struct Candidate : IComparable<Candidate>
{
    public Match Match { get; }
    public IBlockParser Parser { get; }

    public Candidate(Match result, IBlockParser parser)
    {
        Match = result;
        Parser = parser;
    }

    public int CompareTo(Candidate other)
        => Match.Index.CompareTo(other.Match.Index);
}
