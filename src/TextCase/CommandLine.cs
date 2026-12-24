namespace TextCase;

internal static class CommandLine
{
    /// <summary>The usage text; its four lines are separated by "\n", the caller writes them out with its own line break.</summary>
    internal const string UsageText =
        "Usage: textcase [--quiet] <case> [text]\n" +
        "Cases: upper, lower, title, sentence, swap, alternate, reverse, double, wide, dashed, dotted, snake\n" +
        "Without text, textcase reads standard input.\n" +
        "Options: --help (-h), --version, --quiet (-q)";

    internal static ParseResult Parse(string[] args)
    {
        bool quiet = false;
        int index = 0;
        while (index < args.Length && args[index].StartsWith('-'))
        {
            string option = args[index];
            switch (option.ToLowerInvariant())
            {
                case "--help" or "-h":
                    return new ParseResult.HelpRequest();
                case "--version":
                    return new ParseResult.VersionRequest();
                case "--quiet" or "-q":
                    quiet = true;
                    index++;
                    break;
                default:
                    return new ParseResult.UsageError($"Unknown option {Quote(option)}.");
            }
        }

        if (index == args.Length)
        {
            return new ParseResult.UsageError("No case given.");
        }

        string caseName = args[index];
        LetterCase? letterCase = caseName.ToLowerInvariant() switch
        {
            "upper" => LetterCase.Upper,
            "lower" => LetterCase.Lower,
            "title" => LetterCase.Title,
            "sentence" => LetterCase.Sentence,
            "swap" => LetterCase.Swap,
            "alternate" => LetterCase.Alternate,
            "reverse" => LetterCase.Reverse,
            "double" => LetterCase.Double,
            "wide" => LetterCase.Wide,
            "dashed" => LetterCase.Dashed,
            "dotted" => LetterCase.Dotted,
            "snake" => LetterCase.Snake,
            _ => null,
        };

        if (letterCase is null)
        {
            return new ParseResult.UsageError($"Unknown case {Quote(caseName)}.");
        }

        string? text = args.Length > index + 1 ? string.Join(' ', args[(index + 1)..]) : null;
        return new ParseResult.Request(letterCase.Value, text, quiet);
    }

    /// <summary>The argument in single quotes, with a line feed written as "\n" and a carriage return as "\r" so that a reason stays on one line.</summary>
    private static string Quote(string argument)
    {
        string escaped = argument
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
        return $"'{escaped}'";
    }
}
