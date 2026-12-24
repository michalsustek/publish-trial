namespace TextCase;

internal abstract record ParseResult
{
    internal sealed record Request(LetterCase LetterCase, string? Text, bool Quiet = false) : ParseResult;

    internal sealed record HelpRequest : ParseResult;

    internal sealed record VersionRequest : ParseResult;

    internal sealed record UsageError(string Reason) : ParseResult;
}
