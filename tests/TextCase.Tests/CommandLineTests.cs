using System.Globalization;

namespace TextCase.Tests;

public class CommandLineTests
{
    [Theory]
    [InlineData("upper", "Upper")]
    [InlineData("lower", "Lower")]
    [InlineData("title", "Title")]
    [InlineData("sentence", "Sentence")]
    [InlineData("UPPER", "Upper")]
    [InlineData("Lower", "Lower")]
    [InlineData("tITLE", "Title")]
    [InlineData("SenTence", "Sentence")]
    [InlineData("swap", "Swap")]
    [InlineData("SWAP", "Swap")]
    [InlineData("SwAp", "Swap")]
    [InlineData("alternate", "Alternate")]
    [InlineData("ALTERNATE", "Alternate")]
    [InlineData("AlTeRnAtE", "Alternate")]
    [InlineData("reverse", "Reverse")]
    [InlineData("REVERSE", "Reverse")]
    [InlineData("ReVeRsE", "Reverse")]
    [InlineData("double", "Double")]
    [InlineData("DOUBLE", "Double")]
    [InlineData("DoUbLe", "Double")]
    [InlineData("wide", "Wide")]
    [InlineData("WIDE", "Wide")]
    [InlineData("WiDe", "Wide")]
    [InlineData("dashed", "Dashed")]
    [InlineData("DASHED", "Dashed")]
    [InlineData("DaShEd", "Dashed")]
    [InlineData("dotted", "Dotted")]
    [InlineData("DOTTED", "Dotted")]
    [InlineData("DoTtEd", "Dotted")]
    [InlineData("snake", "Snake")]
    [InlineData("SNAKE", "Snake")]
    [InlineData("SnAkE", "Snake")]
    public void CaseNameInAnyLetterCaseGivesARequest(string name, string expectedCase)
    {
        ParseResult result = CommandLine.Parse([name, "hi"]);

        Assert.Equal(new ParseResult.Request(Enum.Parse<LetterCase>(expectedCase), "hi"), result);
    }

    [Fact]
    public void RemainingArgumentsAreJoinedWithOneSpace()
    {
        ParseResult result = CommandLine.Parse(["upper", "hello", "big", "world"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "hello big world"), result);
    }

    [Fact]
    public void CaseNamesAfterTheCaseAreText()
    {
        ParseResult result = CommandLine.Parse(["upper", "lower", "TITLE"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "lower TITLE"), result);
    }

    [Fact]
    public void WideAfterAnotherCaseIsTextAndWordsAfterWideAreText()
    {
        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "wide"), CommandLine.Parse(["upper", "wide"]));
        Assert.Equal(new ParseResult.Request(LetterCase.Wide, "2 upper"), CommandLine.Parse(["wide", "2", "upper"]));
    }

    [Fact]
    public void DashedAfterAnotherCaseIsTextAndWordsAfterDashedAreText()
    {
        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "dashed"), CommandLine.Parse(["upper", "dashed"]));
        Assert.Equal(new ParseResult.Request(LetterCase.Dashed, "2 upper"), CommandLine.Parse(["dashed", "2", "upper"]));
    }

    [Fact]
    public void DottedAfterAnotherCaseIsTextAndWordsAfterDottedAreText()
    {
        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "dotted"), CommandLine.Parse(["upper", "dotted"]));
        Assert.Equal(new ParseResult.Request(LetterCase.Dotted, "2 upper"), CommandLine.Parse(["dotted", "2", "upper"]));
    }

    [Fact]
    public void DottedWithoutTextGivesARequestWithoutText()
    {
        Assert.Equal(new ParseResult.Request(LetterCase.Dotted, null), CommandLine.Parse(["dotted"]));
    }

    [Fact]
    public void QuietBeforeDottedGivesAQuietRequest()
    {
        Assert.Equal(new ParseResult.Request(LetterCase.Dotted, "hi", true), CommandLine.Parse(["-q", "dotted", "hi"]));
    }

    [Fact]
    public void SnakeAfterAnotherCaseIsTextAndWordsAfterSnakeAreText()
    {
        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "snake"), CommandLine.Parse(["upper", "snake"]));
        Assert.Equal(new ParseResult.Request(LetterCase.Snake, "2 upper"), CommandLine.Parse(["snake", "2", "upper"]));
    }

    [Fact]
    public void SnakeWithoutTextGivesARequestWithoutText()
    {
        Assert.Equal(new ParseResult.Request(LetterCase.Snake, null), CommandLine.Parse(["snake"]));
    }

    [Fact]
    public void QuietBeforeSnakeGivesAQuietRequest()
    {
        Assert.Equal(new ParseResult.Request(LetterCase.Snake, "hi", true), CommandLine.Parse(["-q", "snake", "hi"]));
    }

    [Fact]
    public void EmptyArgumentsAmongTheTextAreKeptWhenJoining()
    {
        ParseResult result = CommandLine.Parse(["upper", "a", "", "b"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "a  b"), result);
    }

    [Fact]
    public void CaseNameDoesNotDependOnTheCurrentCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            Assert.Equal(new ParseResult.Request(LetterCase.Title, "x"), CommandLine.Parse(["TITLE", "x"]));
            Assert.Equal(new ParseResult.Request(LetterCase.Wide, "x"), CommandLine.Parse(["WIDE", "x"]));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void OptionInAnyLetterCaseDoesNotDependOnTheCurrentCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            Assert.IsType<ParseResult.VersionRequest>(CommandLine.Parse(["--VERSION"]));
            Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse(["--HELP"]));
            Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse(["-H"]));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void NoTextGivesNullText()
    {
        ParseResult result = CommandLine.Parse(["title"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Title, null), result);
    }

    [Fact]
    public void EmptyStringTextIsTextAndNotNull()
    {
        ParseResult result = CommandLine.Parse(["upper", string.Empty]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, string.Empty), result);
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    [InlineData("-x")]
    public void TextStartingWithADashIsText(string text)
    {
        ParseResult result = CommandLine.Parse(["upper", text]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, text), result);
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    public void HelpInFirstPlaceGivesAHelpRequest(string argument)
    {
        Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse([argument]));
    }

    [Fact]
    public void HelpInFirstPlaceWinsOverFurtherArguments()
    {
        Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse(["-h", "upper", "hi"]));
    }

    [Fact]
    public void HelpAfterTheCaseIsNotHelp()
    {
        Assert.IsType<ParseResult.Request>(CommandLine.Parse(["lower", "-h"]));
    }

    [Fact]
    public void VersionInFirstPlaceGivesAVersionRequest()
    {
        Assert.IsType<ParseResult.VersionRequest>(CommandLine.Parse(["--version"]));
    }

    [Theory]
    [InlineData("--Version")]
    [InlineData("--VERSION")]
    [InlineData("--vErSiOn")]
    public void VersionInAnyLetterCaseGivesAVersionRequest(string argument)
    {
        Assert.IsType<ParseResult.VersionRequest>(CommandLine.Parse([argument]));
    }

    [Theory]
    [InlineData("--HELP")]
    [InlineData("--Help")]
    [InlineData("-H")]
    public void HelpInAnyLetterCaseGivesAHelpRequest(string argument)
    {
        Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse([argument]));
    }

    [Fact]
    public void VersionInFirstPlaceWinsOverFurtherArguments()
    {
        Assert.IsType<ParseResult.VersionRequest>(CommandLine.Parse(["--version", "extra", "words"]));
    }

    [Fact]
    public void VersionAfterTheCaseIsText()
    {
        ParseResult result = CommandLine.Parse(["upper", "--version"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "--version"), result);
    }

    [Theory]
    [InlineData("-v", "option")]
    [InlineData("-V", "option")]
    [InlineData("version", "case")]
    [InlineData("-version", "option")]
    [InlineData("--ver", "option")]
    [InlineData("--versions", "option")]
    public void OtherSpellingsOfVersionGiveAUsageError(string argument, string kind)
    {
        ParseResult result = CommandLine.Parse([argument]);

        Assert.Equal(new ParseResult.UsageError($"Unknown {kind} '{argument}'."), result);
    }

    [Fact]
    public void LetterCaseVariantsOfHelpAndVersionAlsoWinOverFurtherArguments()
    {
        Assert.IsType<ParseResult.VersionRequest>(CommandLine.Parse(["--VERSION", "hi"]));
        Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse(["-H", "--version"]));
    }

    [Fact]
    public void HelpAndVersionInAnyLetterCaseAfterTheCaseAreText()
    {
        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "--HELP"), CommandLine.Parse(["upper", "--HELP"]));
        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "-H"), CommandLine.Parse(["upper", "-H"]));
        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "--Version"), CommandLine.Parse(["upper", "--Version"]));
    }

    [Fact]
    public void WhicheverOfHelpAndVersionComesFirstWins()
    {
        Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse(["--help", "--version"]));
        Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse(["-h", "--version"]));
        Assert.IsType<ParseResult.VersionRequest>(CommandLine.Parse(["--version", "--help"]));
        Assert.IsType<ParseResult.VersionRequest>(CommandLine.Parse(["--version", "-h"]));
    }

    [Fact]
    public void NoArgumentsGiveAUsageError()
    {
        ParseResult result = CommandLine.Parse([]);

        Assert.Equal(new ParseResult.UsageError("No case given."), result);
    }

    [Theory]
    [InlineData("kebab", "case")]
    [InlineData("snake_case", "case")]
    [InlineData("snake ", "case")]
    [InlineData("snakes", "case")]
    [InlineData("", "case")]
    [InlineData("Upper ", "case")]
    [InlineData("-x", "option")]
    [InlineData("-help", "option")]
    [InlineData("--h", "option")]
    [InlineData("up", "case")]
    [InlineData("uppercase", "case")]
    [InlineData("rev", "case")]
    [InlineData("reversed", "case")]
    [InlineData("reverse ", "case")]
    [InlineData("upper,lower", "case")]
    [InlineData("swa", "case")]
    [InlineData("swapped", "case")]
    [InlineData("toggle", "case")]
    [InlineData("invert", "case")]
    [InlineData("alt", "case")]
    [InlineData("alternat", "case")]
    [InlineData("alternating", "case")]
    [InlineData("alternate ", "case")]
    [InlineData("dbl", "case")]
    [InlineData("dou", "case")]
    [InlineData("doubled", "case")]
    [InlineData("double ", "case")]
    [InlineData("triple", "case")]
    [InlineData("w", "case")]
    [InlineData("wid", "case")]
    [InlineData("wider", "case")]
    [InlineData("wide ", "case")]
    [InlineData("wide2", "case")]
    [InlineData("dash", "case")]
    [InlineData("dashed ", "case")]
    [InlineData("dashed2", "case")]
    [InlineData("dot", "case")]
    [InlineData("dotted ", "case")]
    [InlineData("dotted2", "case")]
    [InlineData("dots", "case")]
    [InlineData("dotte", "case")]
    [InlineData("spaced", "case")]
    public void UnknownCaseGivesAUsageErrorWithTheArgumentAsTyped(string argument, string kind)
    {
        ParseResult result = CommandLine.Parse([argument, "hi"]);

        Assert.Equal(new ParseResult.UsageError($"Unknown {kind} '{argument}'."), result);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    [InlineData("3")]
    public void NumbersAreNotCaseNames(string argument)
    {
        ParseResult result = CommandLine.Parse([argument]);

        Assert.Equal(new ParseResult.UsageError($"Unknown case '{argument}'."), result);
    }

    [Theory]
    [InlineData("--verson")]
    [InlineData("-v")]
    [InlineData("-V")]
    [InlineData("-x")]
    [InlineData("-Help")]
    [InlineData("--H")]
    [InlineData("--Verson")]
    [InlineData("--VERS\U00000130ON")]
    [InlineData("-upper")]
    [InlineData("--upper")]
    [InlineData("-1")]
    [InlineData("-")]
    [InlineData("--")]
    public void ArgumentWithADashInFrontIsAnUnknownOption(string argument)
    {
        ParseResult result = CommandLine.Parse([argument]);

        Assert.Equal(new ParseResult.UsageError($"Unknown option '{argument}'."), result);
    }

    [Fact]
    public void ArgumentsAfterAnUnknownOptionPlayNoPart()
    {
        ParseResult result = CommandLine.Parse(["--verson", "hi"]);

        Assert.Equal(new ParseResult.UsageError("Unknown option '--verson'."), result);
    }

    [Theory]
    [InlineData("\U00002013version")]
    [InlineData("\U00002014version")]
    [InlineData("ver-son")]
    [InlineData("kebab")]
    [InlineData("")]
    [InlineData("3")]
    public void ArgumentWithoutAnOrdinaryHyphenInFrontIsAnUnknownCase(string argument)
    {
        ParseResult result = CommandLine.Parse([argument]);

        Assert.Equal(new ParseResult.UsageError($"Unknown case '{argument}'."), result);
    }

    [Fact]
    public void UnknownOptionAfterTheCaseIsText()
    {
        ParseResult result = CommandLine.Parse(["upper", "--verson"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "--verson"), result);
    }

    [Fact]
    public void LineFeedInAnUnknownCaseIsWrittenAsBackslashN()
    {
        ParseResult result = CommandLine.Parse(["up\nper"]);

        Assert.Equal(new ParseResult.UsageError("Unknown case 'up\\nper'."), result);
    }

    [Fact]
    public void LineFeedInAnUnknownOptionIsWrittenAsBackslashN()
    {
        ParseResult result = CommandLine.Parse(["--ver\nsion"]);

        Assert.Equal(new ParseResult.UsageError("Unknown option '--ver\\nsion'."), result);
    }

    [Theory]
    [InlineData("up\rper", "Unknown case 'up\\rper'.")]
    [InlineData("up\r\nper", "Unknown case 'up\\r\\nper'.")]
    [InlineData("\n", "Unknown case '\\n'.")]
    [InlineData("upper\n", "Unknown case 'upper\\n'.")]
    [InlineData("-\r\n", "Unknown option '-\\r\\n'.")]
    [InlineData("--ver\r\nsion", "Unknown option '--ver\\r\\nsion'.")]
    public void LineBreaksInTheArgumentAreWrittenAsBackslashRAndBackslashN(string argument, string expectedReason)
    {
        ParseResult result = CommandLine.Parse([argument]);

        Assert.Equal(new ParseResult.UsageError(expectedReason), result);
    }

    [Theory]
    [InlineData("a\n\nb\n", "Unknown case 'a\\n\\nb\\n'.")]
    [InlineData("a\r\rb\r", "Unknown case 'a\\r\\rb\\r'.")]
    [InlineData("a\n\rb", "Unknown case 'a\\n\\rb'.")]
    [InlineData("-\n-\n", "Unknown option '-\\n-\\n'.")]
    public void EveryLineBreakInTheArgumentIsWritten(string argument, string expectedReason)
    {
        ParseResult result = CommandLine.Parse([argument]);

        Assert.Equal(new ParseResult.UsageError(expectedReason), result);
    }

    [Theory]
    [InlineData("--help\n", "Unknown option '--help\\n'.")]
    [InlineData("--version\r\n", "Unknown option '--version\\r\\n'.")]
    [InlineData("-h\n", "Unknown option '-h\\n'.")]
    public void LineBreakAfterAnOptionNameStopsItFromMatching(string argument, string expectedReason)
    {
        ParseResult result = CommandLine.Parse([argument]);

        Assert.Equal(new ParseResult.UsageError(expectedReason), result);
    }

    [Theory]
    [InlineData("UP\nPER", "Unknown case 'UP\\nPER'.")]
    [InlineData("--VER\nSION", "Unknown option '--VER\\nSION'.")]
    public void LineBreakReasonKeepsTheCaseOfTheArgument(string argument, string expectedReason)
    {
        ParseResult result = CommandLine.Parse([argument]);

        Assert.Equal(new ParseResult.UsageError(expectedReason), result);
    }

    [Theory]
    [InlineData("up\tper", "case")]
    [InlineData("up\\nper", "case")]
    [InlineData("up\U00002028per", "case")]
    [InlineData("up\U00002029per", "case")]
    [InlineData("up\U00000085per", "case")]
    [InlineData("up\U0000000Bper", "case")]
    [InlineData("up\U0000000Cper", "case")]
    [InlineData("-up\U00002028per", "option")]
    public void OtherCharactersInTheArgumentStayAsTyped(string argument, string kind)
    {
        ParseResult result = CommandLine.Parse([argument]);

        Assert.Equal(new ParseResult.UsageError($"Unknown {kind} '{argument}'."), result);
    }

    [Fact]
    public void UsageTextIsTheFourLines()
    {
        string[] lines = CommandLine.UsageText.Split('\n');

        Assert.Equal(
            [
                "Usage: textcase [--quiet] <case> [text]",
                "Cases: upper, lower, title, sentence, swap, alternate, reverse, double, wide, dashed, dotted, snake",
                "Without text, textcase reads standard input.",
                "Options: --help (-h), --version, --quiet (-q)",
            ],
            lines);
    }

    [Theory]
    [InlineData("--quiet")]
    [InlineData("-q")]
    [InlineData("--QUIET")]
    [InlineData("-Q")]
    [InlineData("--Quiet")]
    public void QuietOptionInAnyLetterCaseBeforeTheCaseGivesAQuietRequest(string option)
    {
        ParseResult result = CommandLine.Parse([option, "upper", "hi"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "hi", Quiet: true), result);
    }

    [Fact]
    public void QuietWithoutTextGivesAQuietRequestWithNullText()
    {
        ParseResult result = CommandLine.Parse(["--quiet", "upper"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, null, Quiet: true), result);
    }

    [Fact]
    public void QuietGivenTwiceIsTheSameAsOnce()
    {
        ParseResult result = CommandLine.Parse(["--quiet", "-q", "upper", "hi"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "hi", Quiet: true), result);
    }

    [Theory]
    [InlineData("--quiet", "--help")]
    [InlineData("--help", "--quiet")]
    public void HelpWithQuietInEitherOrderGivesAHelpRequest(string first, string second)
    {
        Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse([first, second]));
    }

    [Theory]
    [InlineData("-q", "--version")]
    [InlineData("--version", "-q")]
    public void VersionWithQuietInEitherOrderGivesAVersionRequest(string first, string second)
    {
        Assert.IsType<ParseResult.VersionRequest>(CommandLine.Parse([first, second]));
    }

    [Fact]
    public void QuietAloneGivesNoCaseGiven()
    {
        ParseResult result = CommandLine.Parse(["--quiet"]);

        Assert.Equal(new ParseResult.UsageError("No case given."), result);
    }

    [Fact]
    public void UnknownCaseAfterQuietGivesAUsageError()
    {
        ParseResult result = CommandLine.Parse(["--quiet", "kebab", "hi"]);

        Assert.Equal(new ParseResult.UsageError("Unknown case 'kebab'."), result);
    }

    [Theory]
    [InlineData("--quiet", "--verbose")]
    [InlineData("--verbose", "--quiet")]
    public void UnknownOptionBeforeTheCaseIsReportedWhateverSideOfQuietItIsOn(string first, string second)
    {
        ParseResult result = CommandLine.Parse([first, second, "upper", "hi"]);

        Assert.Equal(new ParseResult.UsageError("Unknown option '--verbose'."), result);
    }

    [Theory]
    [InlineData("-qq")]
    [InlineData("--quiet=yes")]
    public void BundledOrValuedQuietIsAnUnknownOption(string argument)
    {
        ParseResult result = CommandLine.Parse([argument, "upper", "hi"]);

        Assert.Equal(new ParseResult.UsageError($"Unknown option '{argument}'."), result);
    }

    [Fact]
    public void QuietAfterTheCaseIsTextAndNotQuiet()
    {
        ParseResult result = CommandLine.Parse(["upper", "--quiet"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "--quiet"), result);
        Assert.False(((ParseResult.Request)result).Quiet);
    }

    [Fact]
    public void ShortQuietAmongTheTextIsTextAndNotQuiet()
    {
        ParseResult result = CommandLine.Parse(["upper", "-q", "hi"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "-q hi"), result);
        Assert.False(((ParseResult.Request)result).Quiet);
    }

    [Fact]
    public void QuietRequestJoinsAllTheTextAfterTheCaseWithOneSpace()
    {
        ParseResult result = CommandLine.Parse(["-q", "upper", "a", "", "b"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, "a  b", Quiet: true), result);
    }

    [Fact]
    public void QuietRequestWithEmptyTextHasEmptyTextAndNotNull()
    {
        ParseResult result = CommandLine.Parse(["--quiet", "upper", string.Empty]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, string.Empty, Quiet: true), result);
    }

    [Theory]
    [InlineData("-q")]
    [InlineData("--quiet")]
    [InlineData("--help")]
    [InlineData("-x")]
    [InlineData("--version")]
    public void OptionsAfterTheCaseOfAQuietRequestAreText(string text)
    {
        ParseResult result = CommandLine.Parse(["--quiet", "upper", text, "x"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Upper, text + " x", Quiet: true), result);
    }

    [Fact]
    public void CaseNameInAnyLetterCaseAfterQuietGivesAQuietRequest()
    {
        ParseResult result = CommandLine.Parse(["-q", "TiTlE", "hi"]);

        Assert.Equal(new ParseResult.Request(LetterCase.Title, "hi", Quiet: true), result);
    }

    [Fact]
    public void HelpAndVersionInAnyLetterCaseAfterQuietWinOverFurtherArguments()
    {
        Assert.IsType<ParseResult.HelpRequest>(CommandLine.Parse(["-Q", "--HELP", "upper", "hi"]));
        Assert.IsType<ParseResult.VersionRequest>(CommandLine.Parse(["--QUIET", "--VERSION", "upper", "hi"]));
    }

    [Fact]
    public void EmptyArgumentAfterQuietIsAnUnknownCase()
    {
        ParseResult result = CommandLine.Parse(["--quiet", string.Empty, "upper"]);

        Assert.Equal(new ParseResult.UsageError("Unknown case ''."), result);
    }

    [Fact]
    public void LineFeedInAnUnknownOptionAfterQuietIsWrittenAsBackslashN()
    {
        ParseResult result = CommandLine.Parse(["--quiet", "--ver\nsion", "upper"]);

        Assert.Equal(new ParseResult.UsageError("Unknown option '--ver\\nsion'."), result);
    }

    [Fact]
    public void QuietInAnyLetterCaseDoesNotDependOnTheCurrentCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            Assert.Equal(new ParseResult.Request(LetterCase.Upper, "x", Quiet: true), CommandLine.Parse(["--QUIET", "upper", "x"]));
            Assert.Equal(new ParseResult.Request(LetterCase.Upper, "x", Quiet: true), CommandLine.Parse(["-Q", "upper", "x"]));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void RequestWithoutQuietIsNotQuiet()
    {
        ParseResult result = CommandLine.Parse(["upper", "hi"]);

        Assert.False(((ParseResult.Request)result).Quiet);
    }
}
