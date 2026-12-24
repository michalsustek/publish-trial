namespace TextCase.Tests;

public class AppTests
{
    private const string UsageLines = "Usage: textcase [--quiet] <case> [text]\nCases: upper, lower, title, sentence, swap, alternate, reverse, double, wide, dashed, dotted, snake\nWithout text, textcase reads standard input.\nOptions: --help (-h), --version, --quiet (-q)";

    private sealed class Run
    {
        internal int ExitCode { get; init; }

        internal string Output { get; init; } = "";

        internal string Error { get; init; } = "";
    }

    private static Run Execute(string[] args, string input = "")
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };
        int exitCode = App.Run(args, new StringReader(input), output, error);
        return new Run { ExitCode = exitCode, Output = output.ToString(), Error = error.ToString() };
    }

    private sealed class FailingReader : TextReader
    {
        public override int Peek() => throw new InvalidOperationException("The input must not be read.");

        public override int Read() => throw new InvalidOperationException("The input must not be read.");

        public override string ReadToEnd() => throw new InvalidOperationException("The input must not be read.");
    }

    private static Run ExecuteWithoutReadingInput(string[] args)
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };
        int exitCode = App.Run(args, new FailingReader(), output, error);
        return new Run { ExitCode = exitCode, Output = output.ToString(), Error = error.ToString() };
    }

    [Theory]
    [InlineData("--quiet", "upper", "hi")]
    [InlineData("-q", "upper", "hi")]
    [InlineData("--QUIET", "upper", "hi")]
    [InlineData("-Q", "upper", "hi")]
    [InlineData("--Quiet", "upper", "hi")]
    [InlineData("--quiet", "upper", "")]
    public void QuietWithTextWritesNothingAndDoesNotReadTheInput(string option, string letterCase, string text)
    {
        Run run = ExecuteWithoutReadingInput([option, letterCase, text]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void QuietGivenTwiceWritesNothingAndDoesNotReadTheInput()
    {
        Run run = ExecuteWithoutReadingInput(["--quiet", "-q", "upper", "hi"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void QuietWithoutTextReadsTheInputToItsEndAndWritesNothing()
    {
        using StringReader input = new("hi\n");
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["--quiet", "upper"], input, output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal(-1, input.Peek());
        Assert.Equal("", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Theory]
    [InlineData("one\ntwo\n")]
    [InlineData("one\ntwo")]
    public void QuietWithoutTextReadsMultiLineInputToItsEnd(string text)
    {
        using StringReader input = new(text);
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["--quiet", "upper"], input, output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal(-1, input.Peek());
        Assert.Equal("", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Theory]
    [InlineData("upper")]
    [InlineData("lower")]
    [InlineData("title")]
    [InlineData("sentence")]
    [InlineData("swap")]
    [InlineData("alternate")]
    [InlineData("reverse")]
    [InlineData("double")]
    [InlineData("wide")]
    [InlineData("dashed")]
    [InlineData("dotted")]
    [InlineData("snake")]
    public void QuietWritesNothingWithEachCase(string letterCase)
    {
        Run withText = Execute(["--quiet", letterCase, "Hello world"]);
        Run fromInput = Execute(["--quiet", letterCase], "Hello world\n");

        Assert.Equal(0, withText.ExitCode);
        Assert.Equal("", withText.Output);
        Assert.Equal("", withText.Error);
        Assert.Equal(0, fromInput.ExitCode);
        Assert.Equal("", fromInput.Output);
        Assert.Equal("", fromInput.Error);
    }

    [Theory]
    [InlineData("--quiet", "--help")]
    [InlineData("--help", "--quiet")]
    public void QuietNextToHelpStillPrintsTheUsageText(string first, string second)
    {
        Run run = ExecuteWithoutReadingInput([first, second]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(UsageLines + "\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Theory]
    [InlineData("-q", "--version")]
    [InlineData("--version", "-q")]
    public void QuietNextToVersionStillPrintsTheVersion(string first, string second)
    {
        Run run = ExecuteWithoutReadingInput([first, second]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("textcase 1.0.0\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Theory]
    [InlineData(new[] { "--quiet" }, "No case given.")]
    [InlineData(new[] { "--quiet", "kebab", "hi" }, "Unknown case 'kebab'.")]
    [InlineData(new[] { "--quiet", "--verbose", "upper", "hi" }, "Unknown option '--verbose'.")]
    [InlineData(new[] { "--verbose", "--quiet", "upper", "hi" }, "Unknown option '--verbose'.")]
    [InlineData(new[] { "-qq", "upper", "hi" }, "Unknown option '-qq'.")]
    [InlineData(new[] { "--quiet=yes", "upper", "hi" }, "Unknown option '--quiet=yes'.")]
    public void QuietWithAUsageErrorWritesReasonAndUsageToError(string[] args, string expectedReason)
    {
        Run run = ExecuteWithoutReadingInput(args);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal("", run.Output);
        Assert.Equal(expectedReason + "\n" + UsageLines + "\n", run.Error);
    }

    [Theory]
    [InlineData(new[] { "upper", "--quiet" }, "--QUIET\n")]
    [InlineData(new[] { "upper", "-q", "hi" }, "-Q HI\n")]
    public void QuietAfterTheCaseIsConvertedAsText(string[] args, string expectedOutput)
    {
        Run run = ExecuteWithoutReadingInput(args);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expectedOutput, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void WithoutQuietTheTextIsWrittenAsBefore()
    {
        Run run = ExecuteWithoutReadingInput(["upper", "hi"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("HI\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void TextFromArgumentsIsConvertedAndEndsWithALineBreak()
    {
        Run run = Execute(["upper", "hello", "world"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("HELLO WORLD\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void EmptyTextArgumentPrintsAnEmptyLine()
    {
        Run run = Execute(["upper", ""]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void TextInArgumentsDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["lower", "ABC"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("abc\n", output.ToString());
    }

    [Fact]
    public void LineBreakUsesTheNewLineOfTheWriter()
    {
        using StringWriter output = new() { NewLine = "\r\n" };
        using StringWriter error = new();

        App.Run(["upper", "a"], new StringReader(""), output, error);

        Assert.Equal("A\r\n", output.ToString());
    }

    [Theory]
    [InlineData("upper", "hello world", "HELLO WORLD")]
    [InlineData("lower", "HELLO World", "hello world")]
    [InlineData("title", "hello big world", "Hello Big World")]
    [InlineData("sentence", "hello. big world", "Hello. Big world")]
    [InlineData("swap", "Hello World", "hELLO wORLD")]
    [InlineData("alternate", "hello world", "HeLlO wOrLd")]
    [InlineData("reverse", "hello world", "dlrow olleh")]
    [InlineData("double", "Hello", "HHeelllloo")]
    [InlineData("wide", "abc", "a b c")]
    [InlineData("WIDE", "abc", "a b c")]
    [InlineData("WiDe", "abc", "a b c")]
    [InlineData("dashed", "abc", "a-b-c")]
    [InlineData("DASHED", "abc", "a-b-c")]
    [InlineData("DaShEd", "abc", "a-b-c")]
    [InlineData("dotted", "abc", "a.b.c")]
    [InlineData("DOTTED", "abc", "a.b.c")]
    [InlineData("DoTtEd", "abc", "a.b.c")]
    [InlineData("snake", "Hello World", "hello_world")]
    [InlineData("SNAKE", "a b", "a_b")]
    [InlineData("SnAkE", "a b", "a_b")]
    public void EachCaseConvertsTheText(string letterCase, string text, string expected)
    {
        Run run = Execute([letterCase, text]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected + "\n", run.Output);
    }

    [Theory]
    [InlineData("hello", "HELLO")]
    [InlineData("hello\n", "HELLO\n")]
    [InlineData("hello\r\n", "HELLO\r\n")]
    [InlineData("one\ntwo\n", "ONE\nTWO\n")]
    [InlineData("one\r\ntwo\r\n", "ONE\r\nTWO\r\n")]
    [InlineData("", "")]
    public void TextFromInputIsPassedThroughWithoutChangingLineBreaks(string input, string expected)
    {
        Run run = Execute(["upper"], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void TextFromInputIsConvertedWithTheGivenCase()
    {
        Run run = Execute(["title"], "hello big\nworld");

        Assert.Equal("Hello Big\nWorld", run.Output);
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    public void HelpIsWrittenToOutput(string argument)
    {
        Run run = Execute([argument]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(UsageLines + "\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Theory]
    [InlineData("--HELP")]
    [InlineData("--Help")]
    [InlineData("-H")]
    public void HelpInAnyLetterCaseIsWrittenToOutput(string argument)
    {
        Run run = Execute([argument]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(UsageLines + "\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void HelpUsesTheNewLineOfTheWriter()
    {
        using StringWriter output = new() { NewLine = "\r\n" };
        using StringWriter error = new();

        App.Run(["--help"], new StringReader(""), output, error);

        Assert.Equal(UsageLines.Replace("\n", "\r\n", StringComparison.Ordinal) + "\r\n", output.ToString());
    }

    [Fact]
    public void VersionIsWrittenToOutput()
    {
        Run run = Execute(["--version"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("textcase 1.0.0\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void VersionIsWrittenToOutputAlsoWithArgumentsAfterIt()
    {
        Run run = Execute(["--version", "extra", "words"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("textcase 1.0.0\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void VersionUsesTheNewLineOfTheWriter()
    {
        using StringWriter output = new() { NewLine = "\r\n" };
        using StringWriter error = new();

        App.Run(["--version"], new StringReader(""), output, error);

        Assert.Equal("textcase 1.0.0\r\n", output.ToString());
    }

    [Fact]
    public void VersionDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["--version"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void HelpBeforeVersionPrintsTheUsageText()
    {
        Run run = Execute(["--help", "--version"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(UsageLines + "\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void VersionBeforeHelpPrintsTheVersion()
    {
        Run run = Execute(["--version", "--help"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("textcase 1.0.0\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Theory]
    [InlineData("--VERSION")]
    [InlineData("--Version")]
    [InlineData("--vErSiOn")]
    public void VersionInAnyLetterCaseIsWrittenToOutput(string argument)
    {
        Run run = Execute([argument]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("textcase 1.0.0\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Theory]
    [InlineData("-v")]
    [InlineData("-V")]
    [InlineData("--Verson")]
    [InlineData("--VERS\U00000130ON")]
    public void OtherSpellingsOfVersionWriteReasonAndUsageToError(string argument)
    {
        Run run = Execute([argument]);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal($"Unknown option '{argument}'.\n" + UsageLines + "\n", run.Error);
        Assert.Equal("", run.Output);
    }

    [Theory]
    [InlineData("-Help")]
    [InlineData("--H")]
    public void OtherSpellingsOfHelpWriteReasonAndUsageToError(string argument)
    {
        Run run = Execute([argument]);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal($"Unknown option '{argument}'.\n" + UsageLines + "\n", run.Error);
        Assert.Equal("", run.Output);
    }

    [Theory]
    [InlineData("--verson")]
    [InlineData("-")]
    [InlineData("--")]
    public void UnknownOptionWritesReasonAndUsageToError(string argument)
    {
        Run run = Execute([argument]);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal($"Unknown option '{argument}'.\n" + UsageLines + "\n", run.Error);
        Assert.Equal("", run.Output);
    }

    [Fact]
    public void UnknownOptionDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["--verson"], new FailingReader(), output, error);

        Assert.Equal(2, exitCode);
    }

    [Fact]
    public void UnknownOptionAfterTheCaseIsConvertedAsText()
    {
        Run run = Execute(["upper", "--verson"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("--VERSON\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void VersionAfterTheCaseIsConvertedAsText()
    {
        Run run = Execute(["upper", "--version"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("--VERSION\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void NoArgumentsWritesReasonAndUsageToError()
    {
        Run run = Execute([]);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal("No case given.\n" + UsageLines + "\n", run.Error);
        Assert.Equal("", run.Output);
    }

    [Fact]
    public void UnknownCaseWritesReasonAndUsageToError()
    {
        Run run = Execute(["shout", "hi"]);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal("Unknown case 'shout'.\n" + UsageLines + "\n", run.Error);
        Assert.Equal("", run.Output);
    }

    [Theory]
    [InlineData("up\nper", "Unknown case 'up\\nper'.")]
    [InlineData("--ver\r\nsion", "Unknown option '--ver\\r\\nsion'.")]
    public void LineBreakInTheArgumentKeepsTheReasonOnOneLine(string argument, string expectedReason)
    {
        Run run = Execute([argument, "hi"]);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal(expectedReason + "\n" + UsageLines + "\n", run.Error);
        Assert.Equal(5, run.Error.Split('\n').Length - 1);
        Assert.Equal("", run.Output);
    }

    [Fact]
    public void LineBreakInTheTextIsNotEscaped()
    {
        Run run = Execute(["upper", "a\nb"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("A\nB\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Theory]
    [InlineData("--help", "--HELP")]
    [InlineData("--HELP", "--HELP")]
    [InlineData("-H", "-H")]
    public void HelpAfterTheCaseIsConvertedAsText(string argument, string expectedText)
    {
        Run run = Execute(["upper", argument]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expectedText + "\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Theory]
    [InlineData(new[] { "--help" }, 0)]
    [InlineData(new[] { "--version", "extra" }, 0)]
    [InlineData(new[] { "upper", "" }, 0)]
    [InlineData(new string[0], 2)]
    public void InputIsNotReadUnlessTextIsMissing(string[] args, int expectedExitCode)
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(args, new FailingReader(), output, error);

        Assert.Equal(expectedExitCode, exitCode);
    }

    [Fact]
    public void UsageErrorUsesTheNewLineOfTheErrorWriter()
    {
        using StringWriter output = new();
        using StringWriter error = new() { NewLine = "\r\n" };

        App.Run(["shout"], new StringReader(""), output, error);

        Assert.Equal("Unknown case 'shout'.\r\n" + UsageLines.Replace("\n", "\r\n", StringComparison.Ordinal) + "\r\n", error.ToString());
    }

    [Fact]
    public void TextArgumentThatEndsWithALineBreakGetsAnotherOne()
    {
        Run run = Execute(["upper", "a\n"]);

        Assert.Equal("A\n\n", run.Output);
    }

    [Theory]
    [InlineData("lower", "ONE\nTWO", "one\ntwo")]
    [InlineData("sentence", "first line. SECOND.\nsecond LINE", "First line. Second.\nSecond line")]
    [InlineData("title", "one two\r\nthree", "One Two\r\nThree")]
    [InlineData("swap", "Ab\r\nCd", "aB\r\ncD")]
    [InlineData("alternate", "abc\r\ndef\n", "AbC\r\ndEf\n")]
    [InlineData("reverse", "abc\ndef\n", "cba\nfed\n")]
    [InlineData("double", "ab\ncd\n", "aabb\nccdd\n")]
    [InlineData("wide", "ab\ncd\n", "a b\nc d\n")]
    [InlineData("dashed", "ab\ncd\n", "a-b\nc-d\n")]
    [InlineData("dotted", "ab\ncd\n", "a.b\nc.d\n")]
    [InlineData("snake", "Hello World\n  Foo  Bar  \n", "hello_world\nfoo_bar\n")]
    public void InputIsConvertedWithEachCase(string letterCase, string input, string expected)
    {
        Run run = Execute([letterCase], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void SwapJoinsTheArgumentsAndEndsWithALineBreak()
    {
        Run run = Execute(["swap", "Hello", "World"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("hELLO wORLD\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void SwapWithEmptyTextArgumentPrintsAnEmptyLine()
    {
        Run run = Execute(["swap", ""]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void SwapWithTextInArgumentsDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["SWAP", "aB"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("Ab\n", output.ToString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Hello\n", "hELLO\n")]
    [InlineData("a\r\nB\r\n", "A\r\nb\r\n")]
    public void SwapPassesInputThroughWithItsOwnLineBreaks(string input, string expected)
    {
        Run run = Execute(["swap"], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void AlternateJoinsTheArgumentsAndTheSequenceRunsOnAcrossThem()
    {
        Run run = Execute(["alternate", "abc", "de"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("AbC dE\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void AlternateWithEmptyTextArgumentPrintsAnEmptyLine()
    {
        Run run = Execute(["alternate", ""]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void AlternateWithTextInArgumentsDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["ALTERNATE", "HELLO"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("HeLlO\n", output.ToString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Hello\n", "HeLlO\n")]
    [InlineData("a\r\nB\r\n", "A\r\nb\r\n")]
    public void AlternatePassesInputThroughWithItsOwnLineBreaks(string input, string expected)
    {
        Run run = Execute(["alternate"], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void ReverseJoinsTheArgumentsBeforeReversing()
    {
        Run run = Execute(["reverse", "ab", "cd"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("dc ba\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void ReverseWithEmptyTextArgumentPrintsAnEmptyLine()
    {
        Run run = Execute(["reverse", ""]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void ReverseKeepsTheLineBreaksInATextArgumentAndAddsOneAtTheEnd()
    {
        Run run = Execute(["reverse", "ab\ncd"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("ba\ndc\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void ReverseWithTextInArgumentsDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["REVERSE", "Hello"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("olleH\n", output.ToString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("abc\ndef\n", "cba\nfed\n")]
    [InlineData("ab\r\ncd\r\n", "ba\r\ndc\r\n")]
    public void ReversePassesInputThroughWithItsOwnLineBreaks(string input, string expected)
    {
        Run run = Execute(["reverse"], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DoubleJoinsTheArgumentsBeforeDoubling()
    {
        Run run = Execute(["double", "a", "b"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("aa  bb\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DoubleWithEmptyTextArgumentPrintsAnEmptyLine()
    {
        Run run = Execute(["double", ""]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DoubleKeepsTheLineBreaksInATextArgumentAndAddsOneAtTheEnd()
    {
        Run run = Execute(["double", "ab\ncd"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("aabb\nccdd\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DoubleWithTextInArgumentsDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["DOUBLE", "Hi"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("HHii\n", output.ToString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("ab\ncd\n", "aabb\nccdd\n")]
    [InlineData("ab\r\ncd\r\n", "aabb\r\nccdd\r\n")]
    [InlineData("ab", "aabb")]
    public void DoublePassesInputThroughWithItsOwnLineBreaks(string input, string expected)
    {
        Run run = Execute(["double"], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void WideJoinsTheArgumentsBeforeSpacingOut()
    {
        Run run = Execute(["wide", "a", "b"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("a   b\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void WideWithEmptyTextArgumentPrintsAnEmptyLine()
    {
        Run run = Execute(["wide", ""]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void WideKeepsTheLineBreaksInATextArgumentAndAddsOneAtTheEnd()
    {
        Run run = Execute(["wide", "ab\ncd"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("a b\nc d\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void WideWithTextInArgumentsDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["WIDE", "Hi"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("H i\n", output.ToString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("ab\ncd\n", "a b\nc d\n")]
    [InlineData("ab\r\ncd\r\n", "a b\r\nc d\r\n")]
    [InlineData("ab", "a b")]
    public void WidePassesInputThroughWithItsOwnLineBreaks(string input, string expected)
    {
        Run run = Execute(["wide"], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DashedJoinsTheArgumentsBeforeHyphenating()
    {
        Run run = Execute(["dashed", "a", "b"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("a- -b\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DashedWithEmptyTextArgumentPrintsAnEmptyLine()
    {
        Run run = Execute(["dashed", ""]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DashedKeepsTheLineBreaksInATextArgumentAndAddsOneAtTheEnd()
    {
        Run run = Execute(["dashed", "ab\ncd"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("a-b\nc-d\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DashedWithTextInArgumentsDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["DASHED", "Hi"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("H-i\n", output.ToString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("ab\ncd\n", "a-b\nc-d\n")]
    [InlineData("ab\r\ncd\r\n", "a-b\r\nc-d\r\n")]
    [InlineData("ab", "a-b")]
    public void DashedPassesInputThroughWithItsOwnLineBreaks(string input, string expected)
    {
        Run run = Execute(["dashed"], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DottedJoinsTheArgumentsBeforeDotting()
    {
        Run run = Execute(["dotted", "a", "b"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("a. .b\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DottedWithEmptyTextArgumentPrintsAnEmptyLine()
    {
        Run run = Execute(["dotted", ""]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DottedKeepsTheLineBreaksInATextArgumentAndAddsOneAtTheEnd()
    {
        Run run = Execute(["dotted", "ab\ncd"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("a.b\nc.d\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void DottedWithTextInArgumentsDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["DOTTED", "abc"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("a.b.c\n", output.ToString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("ab\ncd\n", "a.b\nc.d\n")]
    [InlineData("ab\r\ncd\r\n", "a.b\r\nc.d\r\n")]
    [InlineData("ab", "a.b")]
    public void DottedPassesInputThroughWithItsOwnLineBreaks(string input, string expected)
    {
        Run run = Execute(["dotted"], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void SnakeJoinsTheArgumentsBeforeConverting()
    {
        Run run = Execute(["snake", "Hello", "World"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("hello_world\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Theory]
    [InlineData("  ")]
    [InlineData("")]
    public void SnakeWithBlankOrEmptyTextArgumentPrintsAnEmptyLine(string text)
    {
        Run run = Execute(["snake", text]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("\n", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void SnakeWithTextInArgumentsDoesNotReadTheInput()
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };

        int exitCode = App.Run(["snake", "Hello World"], new FailingReader(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("hello_world\n", output.ToString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Hello World\n  Foo  Bar  \n", "hello_world\nfoo_bar\n")]
    [InlineData("a b\r\nc d\r\n", "a_b\r\nc_d\r\n")]
    [InlineData("a b", "a_b")]
    public void SnakePassesInputThroughWithItsOwnLineBreaks(string input, string expected)
    {
        Run run = Execute(["snake"], input);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(expected, run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void QuietWithSnakeWritesNothingAndDoesNotReadTheInput()
    {
        Run run = ExecuteWithoutReadingInput(["-q", "snake", "a b"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("", run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void SnakeCaseIsAnUnknownCaseAndTheUsageTextGoesToTheErrorStream()
    {
        Run run = ExecuteWithoutReadingInput(["snake_case", "hi"]);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal("", run.Output);
        Assert.Equal("Unknown case 'snake_case'.\n" + UsageLines + "\n", run.Error);
    }

    [Fact]
    public void DotIsAnUnknownCaseAndTheUsageTextGoesToTheErrorStream()
    {
        Run run = ExecuteWithoutReadingInput(["dot", "hi"]);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal("", run.Output);
        Assert.Equal("Unknown case 'dot'.\n" + UsageLines + "\n", run.Error);
    }

    [Fact]
    public void UsageErrorDoesNotReadTheInput()
    {
        using StringWriter output = new();
        using StringWriter error = new();

        int exitCode = App.Run(["shout"], new FailingReader(), output, error);

        Assert.Equal(2, exitCode);
    }
}
