using System.Globalization;
using System.Text;

namespace TextCase;

internal static class CaseConverter
{
    internal static string Convert(LetterCase letterCase, string text) => letterCase switch
    {
        LetterCase.Upper => text.ToUpperInvariant(),
        LetterCase.Lower => text.ToLowerInvariant(),
        LetterCase.Title => RaiseAtStarts(text, static (_, _) => true),
        LetterCase.Sentence => RaiseAtStarts(text, static (previous, whitespace) => IsLineBreak(whitespace) || IsSentenceEnd(previous)),
        LetterCase.Swap => MapRunes(text, SwapRune),
        LetterCase.Alternate => AlternateEach(text),
        LetterCase.Reverse => ReverseEachLine(text),
        LetterCase.Double => DoubleEach(text),
        LetterCase.Wide => PutBetween(text, ' '),
        LetterCase.Dashed => PutBetween(text, '-'),
        LetterCase.Dotted => PutBetween(text, '.'),
        LetterCase.Snake => SnakeEachLine(text),
        _ => throw new ArgumentOutOfRangeException(nameof(letterCase), letterCase, "Unknown letter case."),
    };

    // Builds a new string from the text: each rune, in order from the start, is replaced by
    // map(rune). map is called exactly once per rune, so it may keep state between calls.
    private static string MapRunes(string text, Func<Rune, Rune> map)
    {
        StringBuilder result = new(text.Length);

        foreach (Rune rune in text.EnumerateRunes())
        {
            result.Append(map(rune).ToString());
        }

        return result.ToString();
    }

    // A character that has both a different lower and a different upper form (a title-case
    // digraph) stays as it is; otherwise it takes its lower form, or else its upper form.
    private static Rune SwapRune(Rune rune)
    {
        Rune lower = Rune.ToLowerInvariant(rune);
        Rune upper = Rune.ToUpperInvariant(rune);

        if (lower != rune && upper != rune)
        {
            return rune;
        }

        return lower != rune ? lower : upper;
    }

    // Every character that takes a turn is written upper on an even turn and lower on an odd
    // turn; where it has no such form it stays as it is. All other characters are unchanged.
    private static string AlternateEach(string text)
    {
        bool upperTurn = true;

        return MapRunes(text, rune =>
        {
            if (!TakesTurn(rune))
            {
                return rune;
            }

            Rune current = upperTurn ? Rune.ToUpperInvariant(rune) : Rune.ToLowerInvariant(rune);
            upperTurn = !upperTurn;
            return current;
        });
    }

    // A character takes a turn if it is a cased letter, if a conversion changes it
    // (circled letters, Roman-numeral characters) or if it is a decimal digit.
    private static bool TakesTurn(Rune rune) =>
        Rune.GetUnicodeCategory(rune) is UnicodeCategory.UppercaseLetter
            or UnicodeCategory.LowercaseLetter
            or UnicodeCategory.TitlecaseLetter
        || Rune.ToLowerInvariant(rune) != rune
        || Rune.ToUpperInvariant(rune) != rune
        || Rune.IsDigit(rune);

    // Replaces every broken character with U+FFFD, then writes the characters of each line
    // (cut at every LF and CR) in reverse order. The line-break characters stay where they are.
    private static string ReverseEachLine(string text)
    {
        string cleaned = MapRunes(text, static rune => rune);
        StringBuilder result = new(cleaned.Length);
        int lineStart = 0;

        for (int index = 0; index < cleaned.Length; index++)
        {
            if (cleaned[index] is '\n' or '\r')
            {
                AppendReversed(result, cleaned.AsSpan(lineStart, index - lineStart));
                result.Append(cleaned[index]);
                lineStart = index + 1;
            }
        }

        AppendReversed(result, cleaned.AsSpan(lineStart));

        return result.ToString();
    }

    // Appends the line with its extended grapheme clusters in reverse order; the characters
    // inside a cluster keep their order.
    private static void AppendReversed(StringBuilder result, ReadOnlySpan<char> line)
    {
        List<int> lengths = [];

        for (int start = 0; start < line.Length;)
        {
            int length = StringInfo.GetNextTextElementLength(line[start..]);
            lengths.Add(length);
            start += length;
        }

        int end = line.Length;

        for (int index = lengths.Count - 1; index >= 0; index--)
        {
            result.Append(line[(end - lengths[index])..end]);
            end -= lengths[index];
        }
    }

    // Replaces every broken character with U+FFFD, then writes each extended grapheme cluster
    // twice. A cluster that starts with LF or CR is a line break (LF, CR or CR LF, nothing
    // else) and is written once.
    private static string DoubleEach(string text)
    {
        string cleaned = MapRunes(text, static rune => rune);
        StringBuilder result = new(cleaned.Length * 2);

        for (int start = 0; start < cleaned.Length;)
        {
            int length = StringInfo.GetNextTextElementLength(cleaned.AsSpan(start));
            ReadOnlySpan<char> cluster = cleaned.AsSpan(start, length);

            result.Append(cluster);

            if (cluster[0] is not ('\n' or '\r'))
            {
                result.Append(cluster);
            }

            start += length;
        }

        return result.ToString();
    }

    // Replaces every broken character with U+FFFD, then writes the extended grapheme clusters
    // in order with one separator between every two of them, unless one of the two is a line
    // break (a cluster that starts with LF or CR). Line breaks are written as they are.
    private static string PutBetween(string text, char separator)
    {
        string cleaned = MapRunes(text, static rune => rune);
        StringBuilder result = new(cleaned.Length * 2);
        bool previousIsCharacter = false;

        for (int start = 0; start < cleaned.Length;)
        {
            int length = StringInfo.GetNextTextElementLength(cleaned.AsSpan(start));
            bool isCharacter = cleaned[start] is not ('\n' or '\r');

            if (isCharacter && previousIsCharacter)
            {
                result.Append(separator);
            }

            result.Append(cleaned, start, length);
            previousIsCharacter = isCharacter;
            start += length;
        }

        return result.ToString();
    }

    // Lowers the text, then writes every run of blanks (white space other than LF and CR) as one
    // underscore, except at the start and at the end of a line, where it is dropped. It looks at
    // single chars, so a broken character passes through as ToLowerInvariant leaves it.
    private static string SnakeEachLine(string text)
    {
        string lowered = text.ToLowerInvariant();
        StringBuilder result = new(lowered.Length);
        bool blanksPending = false;
        bool lineHasCharacter = false;

        foreach (char character in lowered)
        {
            if (character is '\n' or '\r')
            {
                blanksPending = false;
                lineHasCharacter = false;
                result.Append(character);
            }
            else if (char.IsWhiteSpace(character))
            {
                blanksPending = true;
            }
            else
            {
                if (blanksPending && lineHasCharacter)
                {
                    result.Append('_');
                }

                blanksPending = false;
                lineHasCharacter = true;
                result.Append(character);
            }
        }

        return result.ToString();
    }

    // A letter, or any character that has an upper form (circled letters, Roman numerals).
    private static bool TakesStart(Rune rune) => Rune.IsLetter(rune) || Rune.ToUpperInvariant(rune) != rune;

    private static bool IsLineBreak(Rune rune) => rune.Value is '\n' or '\r';

    private static bool IsSentenceEnd(Rune rune) => rune.Value is '.' or '!' or '?';

    // Lowers the text, then raises the first letter at the start of the text and after
    // every whitespace character for which opensStart(previous, whitespace) is true.
    // At a start the next character that takes it decides (see TakesStart), or a digit;
    // other characters are skipped.
    private static string RaiseAtStarts(string text, Func<Rune, Rune, bool> opensStart)
    {
        bool startPending = true;
        Rune previous = default;

        return MapRunes(text.ToLowerInvariant(), rune =>
        {
            Rune current = rune;

            if (Rune.IsWhiteSpace(rune))
            {
                startPending |= opensStart(previous, rune);
            }
            else if (startPending && TakesStart(rune))
            {
                current = Rune.ToUpperInvariant(rune);
                startPending = false;
            }
            else if (startPending && Rune.IsDigit(rune))
            {
                startPending = false;
            }

            previous = rune;
            return current;
        });
    }
}
