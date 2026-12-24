using System.Globalization;

namespace TextCase.Tests;

public class CaseConverterTests
{
    [Theory]
    [InlineData("hello world", "HELLO WORLD")]
    [InlineData("Hello WoRLd", "HELLO WORLD")]
    [InlineData("café žluťoučký", "CAFÉ ŽLUŤOUČKÝ")]
    [InlineData("", "")]
    [InlineData("one\ntwo\r\nthree", "ONE\nTWO\r\nTHREE")]
    public void UpperRaisesEveryLetterAndKeepsEverythingElse(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Upper, text));
    }

    [Theory]
    [InlineData("HELLO WORLD", "hello world")]
    [InlineData("Hello WoRLd", "hello world")]
    [InlineData("CAFÉ ŽLUŤOUČKÝ", "café žluťoučký")]
    [InlineData("", "")]
    [InlineData("ONE\nTWO\r\nTHREE", "one\ntwo\r\nthree")]
    public void LowerLowersEveryLetterAndKeepsEverythingElse(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Lower, text));
    }

    [Theory]
    [InlineData("the LORD of the rings", "The Lord Of The Rings")]
    [InlineData("a  b\t\tc   d", "A  B\t\tC   D")]
    [InlineData("  padded text ", "  Padded Text ")]
    [InlineData("well-known", "Well-known")]
    [InlineData("don't", "Don't")]
    [InlineData("3rd place", "3rd Place")]
    [InlineData("(hello \"big\" world", "(Hello \"Big\" World")]
    [InlineData("one two\nthree four\r\nfive", "One Two\nThree Four\r\nFive")]
    [InlineData("one\rtwo", "One\rTwo")]
    [InlineData("日本X Y", "日本x Y")]
    [InlineData("a\U000000A0b\U00002003c", "A\U000000A0B\U00002003C")]
    [InlineData("hello.world", "Hello.world")]
    [InlineData("(3RD place", "(3rd Place")]
    [InlineData("...hello _world", "...Hello _World")]
    [InlineData("čau SVĚTE", "Čau Světe")]
    [InlineData("\U00010428bc \U00010428bc", "\U00010400bc \U00010400bc")]
    [InlineData("one\ftwo", "One\fTwo")]
    [InlineData("one\vtwo", "One\vTwo")]
    [InlineData("one\U00000085two", "One\U00000085Two")]
    [InlineData("one\U00002028two", "One\U00002028Two")]
    [InlineData("one\U00002029two", "One\U00002029Two")]
    [InlineData("\U00000663ABC def", "\U00000663abc Def")]
    [InlineData("\U000000BDabc", "\U000000BDAbc")]
    [InlineData("\U00002460abc", "\U00002460Abc")]
    [InlineData("\U00002167abc", "\U00002167abc")]
    [InlineData("\U00002177 century", "\U00002167 Century")]
    [InlineData("\U000024D7ello world", "\U000024BDello World")]
    [InlineData("(\U000024D7ello", "(\U000024BDello")]
    [InlineData("a\U000024B7c", "A\U000024D1c")]
    [InlineData("x \U00000345abc", "X \U00000399abc")]
    [InlineData("\U00000345abc", "\U00000399abc")]
    [InlineData("\U00002170a", "\U00002160a")]
    [InlineData("\U0000217Fa", "\U0000216Fa")]
    [InlineData("\U000024E9a", "\U000024CFa")]
    [InlineData("\U000024B6ELLO", "\U000024B6ello")]
    [InlineData("\U000024D7 \U000024D7", "\U000024BD \U000024BD")]
    [InlineData("\U00002180abc", "\U00002180Abc")]
    [InlineData("\U000024B5abc", "\U000024B5Abc")]
    [InlineData("\U000024EAabc", "\U000024EAAbc")]
    [InlineData("3\U000024B7c", "3\U000024D1c")]
    [InlineData("a\U00002167c", "A\U00002177c")]
    [InlineData("", "")]
    [InlineData("   ", "   ")]
    public void TitleRaisesTheFirstLetterOfEveryWordAndLowersTheRest(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Title, text));
    }

    [Theory]
    [InlineData("hELLO world. how ARE you?", "Hello world. How are you?")]
    [InlineData("WOW! really? yes. ok", "Wow! Really? Yes. Ok")]
    [InlineData("first LINE\nsecond line\r\nthird line", "First line\nSecond line\r\nThird line")]
    [InlineData("one\rtwo", "One\rTwo")]
    [InlineData("it costs 3.5 apples", "It costs 3.5 apples")]
    [InlineData("3.5 APPLES", "3.5 apples")]
    [InlineData("visit example.com today", "Visit example.com today")]
    [InlineData("e.g. this", "E.g. This")]
    [InlineData("one. 2 apples", "One. 2 apples")]
    [InlineData("one.\ttwo", "One.\tTwo")]
    [InlineData("one.\U000000A0two", "One.\U000000A0Two")]
    [InlineData("one!\ttwo", "One!\tTwo")]
    [InlineData("one?\U000000A0two", "One?\U000000A0Two")]
    [InlineData("one.\ntwo!\r\nthree?\rfour", "One.\nTwo!\r\nThree?\rFour")]
    [InlineData("what?! yes", "What?! Yes")]
    [InlineData("wait... ok", "Wait... Ok")]
    [InlineData("hello.world", "Hello.world")]
    [InlineData("wow!world", "Wow!world")]
    [InlineData("really?yes", "Really?yes")]
    [InlineData("one\U000000A0TWO\tthree", "One\U000000A0two\tthree")]
    [InlineData("a\n2B c", "A\n2b c")]
    [InlineData("a\n\"B\" c", "A\n\"B\" c")]
    [InlineData("\"hello\" WORLD", "\"Hello\" world")]
    [InlineData("(hello) world", "(Hello) world")]
    [InlineData("...hello", "...Hello")]
    [InlineData("one. (3RD thing) two", "One. (3rd thing) two")]
    [InlineData("\n\nhello", "\n\nHello")]
    [InlineData("\U00010428bc. \U00010428bc", "\U00010400bc. \U00010400bc")]
    [InlineData("hi. \"quoted\" (text) here", "Hi. \"Quoted\" (text) here")]
    [InlineData("  padded.   text \n\n next", "  Padded.   Text \n\n Next")]
    [InlineData("čau SVĚTE. ŽLUŤOUČKÝ kůň", "Čau světe. Žluťoučký kůň")]
    [InlineData("one\ftwo", "One\ftwo")]
    [InlineData("one\vtwo", "One\vtwo")]
    [InlineData("one\U00000085two", "One\U00000085two")]
    [InlineData("one\U00002028two", "One\U00002028two")]
    [InlineData("one\U00002029two", "One\U00002029two")]
    [InlineData("one.\ftwo", "One.\fTwo")]
    [InlineData("one.\vtwo", "One.\vTwo")]
    [InlineData("one.\U00000085two", "One.\U00000085Two")]
    [InlineData("one.\U00002028two", "One.\U00002028Two")]
    [InlineData("one.\U00002029two", "One.\U00002029Two")]
    [InlineData("he SAID \"hi.\" NEXT", "He said \"hi.\" next")]
    [InlineData("he SAID \"hi!\" NEXT", "He said \"hi!\" next")]
    [InlineData("he SAID \"hi?\" NEXT", "He said \"hi?\" next")]
    [InlineData("ok (hi.) NEXT", "Ok (hi.) next")]
    [InlineData("ok (hi!) NEXT", "Ok (hi!) next")]
    [InlineData("ok (hi?) NEXT", "Ok (hi?) next")]
    [InlineData("\U00000663ABC def", "\U00000663abc def")]
    [InlineData("\U000000BDabc", "\U000000BDAbc")]
    [InlineData("\U00002167abc", "\U00002167abc")]
    [InlineData("\U00002177 century. \U000024D0bc", "\U00002167 century. \U000024B6bc")]
    [InlineData("(\U000024D7ello", "(\U000024BDello")]
    [InlineData("one. (\U000024D0bc", "One. (\U000024B6bc")]
    [InlineData("one.\n\U000024D0bc", "One.\n\U000024B6bc")]
    [InlineData("one. \U00002177 two", "One. \U00002167 two")]
    [InlineData("one \U000024B7c", "One \U000024D1c")]
    [InlineData("\U000024B6ELLO", "\U000024B6ello")]
    [InlineData("3\U000024B7c", "3\U000024D1c")]
    [InlineData("\U00002180abc", "\U00002180Abc")]
    [InlineData("\U000024B5abc", "\U000024B5Abc")]
    [InlineData("日本X", "日本x")]
    [InlineData("x. \U00000345abc", "X. \U00000399abc")]
    [InlineData("", "")]
    [InlineData("   ", "   ")]
    public void SentenceRaisesTheFirstLetterOfEverySentenceAndLowersTheRest(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Sentence, text));
    }

    [Theory]
    [InlineData("Hello World", "hELLO wORLD")]
    [InlineData("\U000000C9lan caf\U000000E9", "\U000000E9LAN CAF\U000000C9")]
    [InlineData("\U000024B6\U000024D1 \U00002167\U00002177", "\U000024D0\U000024B7 \U00002177\U00002167")]
    [InlineData("\U000001C5", "\U000001C5")]
    [InlineData("\U000001C8", "\U000001C8")]
    [InlineData("\U000001CB", "\U000001CB")]
    [InlineData("\U000001F2", "\U000001F2")]
    [InlineData("\U000001C4", "\U000001C6")]
    [InlineData("\U000001C6", "\U000001C4")]
    [InlineData("\U00001F88", "\U00001F80")]
    [InlineData("\U00001F80", "\U00001F88")]
    [InlineData("\U000000DF", "\U000000DF")]
    [InlineData("\U00000131", "\U00000131")]
    [InlineData("\U00000130", "\U00000130")]
    [InlineData("\U00001E9E", "\U000000DF")]
    [InlineData("\U000000B5", "\U0000039C")]
    [InlineData("\U0000039C", "\U000003BC")]
    [InlineData("\U000003C2", "\U000003A3")]
    [InlineData("\U000003A3", "\U000003C3")]
    [InlineData("\U00010400\U00010428", "\U00010428\U00010400")]
    [InlineData("abc 123, \U00004F60\U0000597D!", "ABC 123, \U00004F60\U0000597D!")]
    [InlineData("", "")]
    [InlineData("one  TWO\t\tthree\r\nFOUR\nfive\r", "ONE  two\t\tTHREE\r\nfour\nFIVE\r")]
    public void SwapTurnsUpperCaseLowerAndLowerCaseUpper(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Swap, text));
    }

    [Fact]
    public void SwapReplacesALoneHighSurrogateWithTheReplacementCharacter()
    {
        string text = "x\U0000D800Y";

        Assert.Equal("X\U0000FFFDy", CaseConverter.Convert(LetterCase.Swap, text));
    }

    [Fact]
    public void SwapReplacesALoneLowSurrogateWithTheReplacementCharacter()
    {
        string text = "x\U0000DC00Y";

        Assert.Equal("X\U0000FFFDy", CaseConverter.Convert(LetterCase.Swap, text));
    }

    [Theory]
    [InlineData("hello world", "HeLlO wOrLd")]
    [InlineData("HELLO", "HeLlO")]
    [InlineData("ab1cd", "Ab1cD")]
    [InlineData("a1b", "A1B")]
    [InlineData("1ab", "1aB")]
    [InlineData("a\U00000663b", "A\U00000663B")]
    [InlineData("a\U000000B2b", "A\U000000B2b")]
    [InlineData("a\U000000BDb", "A\U000000BDb")]
    [InlineData("a-b c", "A-b C")]
    [InlineData("abc\ndef", "AbC\ndEf")]
    [InlineData("stra\U000000DFe", "StRa\U000000DFe")]
    [InlineData("a\U000000DFc", "A\U000000DFC")]
    [InlineData("\U000000C9lan caf\U000000E9", "\U000000C9lAn CaF\U000000E9")]
    [InlineData("\U00004F60a\U0000597Db", "\U00004F60A\U0000597Db")]
    [InlineData("\U000024B6\U000024B7 \U00002177\U00002177", "\U000024B6\U000024D1 \U00002167\U00002177")]
    [InlineData("\U000001C5\U000001C5", "\U000001C4\U000001C6")]
    [InlineData("\U000001C8\U000001C8", "\U000001C7\U000001C9")]
    [InlineData("\U000001CB\U000001CB", "\U000001CA\U000001CC")]
    [InlineData("\U000001F2\U000001F2", "\U000001F1\U000001F3")]
    [InlineData("\U00001E9E\U00001E9E", "\U00001E9E\U000000DF")]
    [InlineData("\U000000B5a", "\U0000039Ca")]
    [InlineData("\U000003C2", "\U000003A3")]
    [InlineData("a\U000003A3", "A\U000003C3")]
    [InlineData("a\U00000138c", "A\U00000138C")]
    [InlineData("a\U00000131c", "A\U00000131C")]
    [InlineData("\U00000131a", "\U00000131a")]
    [InlineData("a\U00000130c", "A\U00000130C")]
    [InlineData("\U00000130a", "\U00000130a")]
    [InlineData("a\U0001D41Ac", "A\U0001D41AC")]
    [InlineData("a\U00002460b", "A\U00002460b")]
    [InlineData("\U00010400\U00010400", "\U00010400\U00010428")]
    [InlineData("", "")]
    public void AlternateWritesTheLettersInTurnUpperAndLower(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Alternate, text));
    }

    [Fact]
    public void AlternateReplacesALoneHighSurrogateWithTheReplacementCharacterAndTakesNoTurn()
    {
        string text = "a" + '\uD800' + "bc";

        Assert.Equal("A\U0000FFFDbC", CaseConverter.Convert(LetterCase.Alternate, text));
    }

    [Fact]
    public void AlternateReplacesALoneLowSurrogateWithTheReplacementCharacterAndTakesNoTurn()
    {
        string text = "a" + '\uDC00' + "bc";

        Assert.Equal("A\U0000FFFDbC", CaseConverter.Convert(LetterCase.Alternate, text));
    }

    [Fact]
    public void AlternateKeepsWhitespaceAndRunsOnAcrossLinesAndRunsOfWhitespace()
    {
        Assert.Equal("A b\t\tC  \r\n d\n\tE f", CaseConverter.Convert(LetterCase.Alternate, "a B\t\tc  \r\n D\n\te F"));
    }

    [Theory]
    [InlineData("Hello World", "dlroW olleH")]
    [InlineData("hello world", "dlrow olleh")]
    [InlineData("a", "a")]
    [InlineData("", "")]
    [InlineData("abc\ndef\n", "cba\nfed\n")]
    [InlineData("ab\r\ncd", "ba\r\ndc")]
    [InlineData("ab\rcd", "ba\rdc")]
    [InlineData("ab\n\ncd", "ba\n\ndc")]
    [InlineData(" a\tb  ", "  b\ta ")]
    [InlineData("abe\U00000301c", "ce\U00000301ba")]
    [InlineData("Caf\U000000E9", "\U000000E9faC")]
    [InlineData("a\U0001F44D\U0001F3FDb", "b\U0001F44D\U0001F3FDa")]
    [InlineData("\U0001F1E8\U0001F1FF\U0001F1F8\U0001F1F0", "\U0001F1F8\U0001F1F0\U0001F1E8\U0001F1FF")]
    [InlineData("\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467x", "x\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467")]
    [InlineData("\U00001100\U00001161\U000011A8a", "a\U00001100\U00001161\U000011A8")]
    [InlineData("a\U00010400b", "b\U00010400a")]
    [InlineData("ab\U00002028cd", "dc\U00002028ba")]
    [InlineData("ab\U00002029cd", "dc\U00002029ba")]
    [InlineData("ab\U00000085cd", "dc\U00000085ba")]
    [InlineData("ab\fcd", "dc\fba")]
    [InlineData("ab\vcd", "dc\vba")]
    [InlineData("\U00000308a", "a\U00000308")]
    [InlineData("\t\U00000301a", "a\U00000301\t")]
    [InlineData("\U0001F1E8\U0001F1FF\U0001F1F8", "\U0001F1F8\U0001F1E8\U0001F1FF")]
    [InlineData("\U000005E9\U000005DC\U000005D5\U000005DD", "\U000005DD\U000005D5\U000005DC\U000005E9")]
    public void ReverseWritesTheCharactersOfEachLineInReverseOrder(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Reverse, text));
    }

    [Fact]
    public void ReverseReplacesALoneHighSurrogateWithTheReplacementCharacterAndReversesIt()
    {
        string text = "a" + '\uD800' + "b";

        Assert.Equal("b\U0000FFFDa", CaseConverter.Convert(LetterCase.Reverse, text));
    }

    [Fact]
    public void ReverseReplacesBrokenCharactersBeforeReversingSoTheyNeverFormAPair()
    {
        string text = "a" + '\uDC00' + '\uD800' + "b";

        Assert.Equal("b\U0000FFFD\U0000FFFDa", CaseConverter.Convert(LetterCase.Reverse, text));
    }

    [Fact]
    public void ReverseReplacesALoneLowSurrogateWithTheReplacementCharacterAndReversesIt()
    {
        string text = "a" + '\uDC00' + "b";

        Assert.Equal("b\U0000FFFDa", CaseConverter.Convert(LetterCase.Reverse, text));
    }

    [Theory]
    [InlineData("ABc", "cBA")]
    [InlineData("xa\U00000301\nb\U00000301y", "a\U00000301x\nyb\U00000301")]
    [InlineData("ab\n\U00000308c", "ba\nc\U00000308")]
    [InlineData("ab\r\U00000308c", "ba\rc\U00000308")]
    [InlineData("ab\r\n\r\ncd\ref", "ba\r\n\r\ndc\rfe")]
    public void ReverseCutsLinesBeforeFindingCharactersAndKeepsLetterCase(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Reverse, text));
    }

    [Fact]
    public void ReverseReplacesALoneSurrogateAtTheEndOfALineAndKeepsTheLineBreak()
    {
        string text = "a" + '\uD800' + "\nb" + '\uDC00' + "\r\nc";

        Assert.Equal("\U0000FFFDa\n\U0000FFFDb\r\nc", CaseConverter.Convert(LetterCase.Reverse, text));
    }

    [Theory]
    [InlineData("Hello World")]
    [InlineData("abc\ndef\n")]
    [InlineData("ab\r\ncd")]
    [InlineData("abe\U00000301c")]
    [InlineData("a\U0001F44D\U0001F3FDb")]
    [InlineData("\U0001F1E8\U0001F1FF\U0001F1F8\U0001F1F0")]
    [InlineData("\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467x")]
    [InlineData("a\U00010400b")]
    public void ReversingTwiceGivesTheOriginalTextBack(string text)
    {
        string once = CaseConverter.Convert(LetterCase.Reverse, text);

        Assert.Equal(text, CaseConverter.Convert(LetterCase.Reverse, once));
    }

    [Fact]
    public void ReverseKeepsEveryLineBreakInPlaceInATextOfWhitespaceAndLineBreaks()
    {
        Assert.Equal("\U00002003\U000000A0\t \r\n\r \n", CaseConverter.Convert(LetterCase.Reverse, " \t\U000000A0\U00002003\r\n\r \n"));
    }

    [Theory]
    [InlineData("Hello", "HHeelllloo")]
    [InlineData("hello world", "hheelllloo  wwoorrlldd")]
    [InlineData("HeLLo", "HHeeLLLLoo")]
    [InlineData("a", "aa")]
    [InlineData("", "")]
    [InlineData("ab\ncd\n", "aabb\nccdd\n")]
    [InlineData("ab\r\ncd", "aabb\r\nccdd")]
    [InlineData("ab\rcd", "aabb\rccdd")]
    [InlineData("ab\n\rcd", "aabb\n\rccdd")]
    [InlineData("ab\n\ncd", "aabb\n\nccdd")]
    [InlineData(" a\tb", "  aa\t\tbb")]
    [InlineData("e\U00000301x", "e\U00000301e\U00000301xx")]
    [InlineData("Caf\U000000E9", "CCaaff\U000000E9\U000000E9")]
    [InlineData("a\U0001F44D\U0001F3FD", "aa\U0001F44D\U0001F3FD\U0001F44D\U0001F3FD")]
    [InlineData("\U0001F1E8\U0001F1FF", "\U0001F1E8\U0001F1FF\U0001F1E8\U0001F1FF")]
    [InlineData("\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467", "\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467")]
    [InlineData("\U00001100\U00001161\U000011A8", "\U00001100\U00001161\U000011A8\U00001100\U00001161\U000011A8")]
    [InlineData("a\U00010400", "aa\U00010400\U00010400")]
    [InlineData("a\U00002028b", "aa\U00002028\U00002028bb")]
    [InlineData("\U00000308a", "\U00000308\U00000308aa")]
    [InlineData("\n\U00000301a", "\n\U00000301\U00000301aa")]
    [InlineData("\U0001F1F8", "\U0001F1F8\U0001F1F8")]
    [InlineData("\U000005E9\U000005DC\U000005D5\U000005DD", "\U000005E9\U000005E9\U000005DC\U000005DC\U000005D5\U000005D5\U000005DD\U000005DD")]
    [InlineData("\n", "\n")]
    [InlineData("\r", "\r")]
    [InlineData("\r\n", "\r\n")]
    [InlineData("\r\n\r\n", "\r\n\r\n")]
    [InlineData("\r\r\n", "\r\r\n")]
    [InlineData("\nab", "\naabb")]
    [InlineData("ab\r\U00000301a", "aabb\r\U00000301\U00000301aa")]
    [InlineData("ab\r\n\U00000301a", "aabb\r\n\U00000301\U00000301aa")]
    [InlineData("a\U0001F1E8\U0001F1FF\U0001F1F8\U0001F1F0", "aa\U0001F1E8\U0001F1FF\U0001F1E8\U0001F1FF\U0001F1F8\U0001F1F0\U0001F1F8\U0001F1F0")]
    [InlineData("\U0001F468\U0000200D\n", "\U0001F468\U0000200D\U0001F468\U0000200D\n")]
    [InlineData("A", "AA")]
    [InlineData("\U00000130", "\U00000130\U00000130")]
    public void DoubleWritesEveryCharacterOfEachLineTwiceAndKeepsLineBreaksSingle(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Double, text));
    }

    [Fact]
    public void DoubleReplacesALoneHighSurrogateWithTheReplacementCharacterAndDoublesIt()
    {
        string text = "a" + '\uD800' + "b";

        Assert.Equal("aa\U0000FFFD\U0000FFFDbb", CaseConverter.Convert(LetterCase.Double, text));
    }

    [Fact]
    public void DoubleReplacesALoneLowSurrogateWithTheReplacementCharacterAndDoublesIt()
    {
        string text = "a" + '\uDC00' + "b";

        Assert.Equal("aa\U0000FFFD\U0000FFFDbb", CaseConverter.Convert(LetterCase.Double, text));
    }

    [Fact]
    public void DoubleReplacesBrokenCharactersBeforeFindingCharactersSoTheyNeverFormAPair()
    {
        string text = "a" + '\uDC00' + '\uD800' + "b";

        Assert.Equal("aa\U0000FFFD\U0000FFFD\U0000FFFD\U0000FFFDbb", CaseConverter.Convert(LetterCase.Double, text));
    }

    [Fact]
    public void DoubleReplacesALoneSurrogateNextToALineBreakAndKeepsTheLineBreakSingle()
    {
        string text = "a" + '\uD800' + "\nb" + '\uDC00' + "\r\nc";

        Assert.Equal("aa\U0000FFFD\U0000FFFD\nbb\U0000FFFD\U0000FFFD\r\ncc", CaseConverter.Convert(LetterCase.Double, text));
    }

    [Fact]
    public void DoubleDoublesEveryWhitespaceCharacterAndKeepsEveryLineBreakSingleAndInPlace()
    {
        Assert.Equal("  \t\t\U000000A0\U000000A0\U00002003\U00002003\r\n\r  \n", CaseConverter.Convert(LetterCase.Double, " \t\U000000A0\U00002003\r\n\r \n"));
    }

    [Theory]
    [InlineData("abc", "a b c")]
    [InlineData("a b", "a   b")]
    [InlineData("Hello", "H e l l o")]
    [InlineData("HeLLo", "H e L L o")]
    [InlineData("a", "a")]
    [InlineData("", "")]
    [InlineData(" a", "  a")]
    [InlineData("a ", "a  ")]
    [InlineData("ab\ncd\n", "a b\nc d\n")]
    [InlineData("ab\r\ncd", "a b\r\nc d")]
    [InlineData("ab\rcd", "a b\rc d")]
    [InlineData("ab\n\rcd", "a b\n\rc d")]
    [InlineData("ab\n\ncd", "a b\n\nc d")]
    [InlineData("\na", "\na")]
    [InlineData("a\tb", "a \t b")]
    [InlineData(" \t\U000000A0\U00002003\r\n\r \n", "  \t \U000000A0 \U00002003\r\n\r \n")]
    [InlineData("e\U00000301x", "e\U00000301 x")]
    [InlineData("Caf\U000000E9", "C a f \U000000E9")]
    [InlineData("a\U0001F44D\U0001F3FD", "a \U0001F44D\U0001F3FD")]
    [InlineData("\U0001F1E8\U0001F1FF\U0001F1E8\U0001F1FF", "\U0001F1E8\U0001F1FF \U0001F1E8\U0001F1FF")]
    [InlineData("\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467a", "\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467 a")]
    [InlineData("\U00001100\U00001161\U000011A8a", "\U00001100\U00001161\U000011A8 a")]
    [InlineData("a\U00010400", "a \U00010400")]
    [InlineData("a\U00002028b", "a \U00002028 b")]
    [InlineData("\U00000308a", "\U00000308 a")]
    [InlineData("a\t\U00000301", "a \t \U00000301")]
    [InlineData("\U000005E9\U000005DC\U000005D5\U000005DD", "\U000005E9 \U000005DC \U000005D5 \U000005DD")]
    [InlineData("\r\n\r\n", "\r\n\r\n")]
    [InlineData("\n\U00000301a", "\n\U00000301 a")]
    [InlineData("ab\r\n\r\ncd", "a b\r\n\r\nc d")]
    [InlineData("\U0001F44D\U0001F3FD\U0001F44D", "\U0001F44D\U0001F3FD \U0001F44D")]
    public void WideWritesOneSpaceBetweenEveryTwoCharactersOfEachLineAndKeepsLineBreaksBare(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Wide, text));
    }

    [Theory]
    [InlineData("a\vb", "a \v b")]
    [InlineData("a\fb", "a \f b")]
    [InlineData("a\U00000085b", "a \U00000085 b")]
    [InlineData("a\U00002029b", "a \U00002029 b")]
    [InlineData("a \nb c", "a  \nb   c")]
    [InlineData("a\n b", "a\n  b")]
    public void WideSpacesOutWhitespaceThatIsNotALineBreakAndKeepsSpacesNextToLineBreaks(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Wide, text));
    }

    [Fact]
    public void WideReplacesALoneHighSurrogateWithTheReplacementCharacterAndSpacesItOut()
    {
        string text = "a" + '\uD800' + "b";

        Assert.Equal("a \U0000FFFD b", CaseConverter.Convert(LetterCase.Wide, text));
    }

    [Fact]
    public void WideReplacesALoneLowSurrogateWithTheReplacementCharacterAndSpacesItOut()
    {
        string text = "a" + '\uDC00' + "b";

        Assert.Equal("a \U0000FFFD b", CaseConverter.Convert(LetterCase.Wide, text));
    }

    [Fact]
    public void WideReplacesALoneSurrogateNextToALineBreakAndKeepsTheLineBreakBare()
    {
        string text = "a" + '\uD800' + "\nb";

        Assert.Equal("a \U0000FFFD\nb", CaseConverter.Convert(LetterCase.Wide, text));
    }

    [Theory]
    [InlineData("abc", "a-b-c")]
    [InlineData("a b", "a- -b")]
    [InlineData("a-b", "a---b")]
    [InlineData("HeLLo", "H-e-L-L-o")]
    [InlineData("a", "a")]
    [InlineData("", "")]
    [InlineData(" a", " -a")]
    [InlineData("a ", "a- ")]
    [InlineData("ab\ncd\n", "a-b\nc-d\n")]
    [InlineData("ab\r\ncd", "a-b\r\nc-d")]
    [InlineData("ab\rcd", "a-b\rc-d")]
    [InlineData("ab\n\rcd", "a-b\n\rc-d")]
    [InlineData("ab\n\ncd", "a-b\n\nc-d")]
    [InlineData("\na", "\na")]
    [InlineData("a\tb", "a-\t-b")]
    [InlineData(" \t\U000000A0\r\n\r \n", " -\t-\U000000A0\r\n\r \n")]
    [InlineData("e\U00000301x", "e\U00000301-x")]
    [InlineData("a\U0001F44D\U0001F3FD", "a-\U0001F44D\U0001F3FD")]
    [InlineData("\U0001F1E8\U0001F1FF\U0001F1E8\U0001F1FF", "\U0001F1E8\U0001F1FF-\U0001F1E8\U0001F1FF")]
    [InlineData("\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467a", "\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467-a")]
    [InlineData("a\U00010400", "a-\U00010400")]
    [InlineData("a\U00002028b", "a-\U00002028-b")]
    [InlineData("a\U00000085b", "a-\U00000085-b")]
    [InlineData("\U00000308a", "\U00000308-a")]
    public void DashedWritesOneHyphenBetweenEveryTwoCharactersOfEachLineAndKeepsLineBreaksBare(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Dashed, text));
    }

    [Theory]
    [InlineData("a\vb", "a-\v-b")]
    [InlineData("a\fb", "a-\f-b")]
    [InlineData("a\U00002029b", "a-\U00002029-b")]
    [InlineData("a \nb c", "a- \nb- -c")]
    [InlineData("a\n b", "a\n -b")]
    public void DashedPutsHyphensAroundWhitespaceThatIsNotALineBreakAndKeepsSpacesNextToLineBreaks(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Dashed, text));
    }

    [Fact]
    public void DashedReplacesALoneHighSurrogateWithTheReplacementCharacterAndHyphenatesIt()
    {
        string text = "a" + '\uD800' + "b";

        Assert.Equal("a-\U0000FFFD-b", CaseConverter.Convert(LetterCase.Dashed, text));
    }

    [Fact]
    public void DashedReplacesALoneLowSurrogateWithTheReplacementCharacterAndHyphenatesIt()
    {
        string text = "a" + '\uDC00' + "b";

        Assert.Equal("a-\U0000FFFD-b", CaseConverter.Convert(LetterCase.Dashed, text));
    }

    [Fact]
    public void DashedReplacesALoneSurrogateNextToALineBreakAndKeepsTheLineBreakBare()
    {
        string text = "a" + '\uD800' + "\nb";

        Assert.Equal("a-\U0000FFFD\nb", CaseConverter.Convert(LetterCase.Dashed, text));
    }

    [Theory]
    [InlineData("\n", "\n")]
    [InlineData("\r", "\r")]
    [InlineData("\r\n", "\r\n")]
    [InlineData("\r\n\r\n", "\r\n\r\n")]
    [InlineData("ab\r\n\r\ncd", "a-b\r\n\r\nc-d")]
    [InlineData("a-\n-b", "a--\n--b")]
    [InlineData("\n\U00000301a", "\n\U00000301-a")]
    [InlineData("ab\r\U00000301a", "a-b\r\U00000301-a")]
    [InlineData("a\t\U00000301", "a-\t-\U00000301")]
    [InlineData("\U0001F44D\U0001F3FD\U0001F44D", "\U0001F44D\U0001F3FD-\U0001F44D")]
    [InlineData("\U0001F1E8\U0001F1FF\U0001F1F8", "\U0001F1E8\U0001F1FF-\U0001F1F8")]
    [InlineData("\U00001100\U00001161\U000011A8a", "\U00001100\U00001161\U000011A8-a")]
    [InlineData("\U000005E9\U000005DC\U000005D5\U000005DD", "\U000005E9-\U000005DC-\U000005D5-\U000005DD")]
    [InlineData("Caf\U000000E9", "C-a-f-\U000000E9")]
    public void DashedKeepsLineBreaksBareAndCharactersWholeInUnusualText(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Dashed, text));
    }

    [Fact]
    public void DashedReplacesBrokenCharactersBeforeFindingCharactersSoTheyNeverFormAPair()
    {
        string text = "a" + '\uDC00' + '\uD800' + "b";

        Assert.Equal("a-\U0000FFFD-\U0000FFFD-b", CaseConverter.Convert(LetterCase.Dashed, text));
    }

    [Fact]
    public void DashedReplacesALoneSurrogateAtTheEndOfALineAndKeepsTheLineBreakBare()
    {
        string text = "a" + '\uD800' + "\r\nb" + '\uDC00' + "\nc";

        Assert.Equal("a-\U0000FFFD\r\nb-\U0000FFFD\nc", CaseConverter.Convert(LetterCase.Dashed, text));
    }

    [Fact]
    public void DashedReplacesALoneSurrogateThatIsTheWholeTextAndAddsNoHyphen()
    {
        Assert.Equal("\U0000FFFD", CaseConverter.Convert(LetterCase.Dashed, "" + '\uD800'));
    }

    [Theory]
    [InlineData("abc", "a.b.c")]
    [InlineData("a b", "a. .b")]
    [InlineData("a.b", "a...b")]
    [InlineData("a-b", "a.-.b")]
    [InlineData("HeLLo", "H.e.L.L.o")]
    [InlineData("a", "a")]
    [InlineData("", "")]
    [InlineData(" a", " .a")]
    [InlineData("a ", "a. ")]
    [InlineData("ab\ncd\n", "a.b\nc.d\n")]
    [InlineData("ab\r\ncd", "a.b\r\nc.d")]
    [InlineData("ab\rcd", "a.b\rc.d")]
    [InlineData("ab\n\rcd", "a.b\n\rc.d")]
    [InlineData("ab\n\ncd", "a.b\n\nc.d")]
    [InlineData("\na", "\na")]
    [InlineData("a\tb", "a.\t.b")]
    [InlineData(" \t\U000000A0\r\n\r \n", " .\t.\U000000A0\r\n\r \n")]
    [InlineData("e\U00000301x", "e\U00000301.x")]
    [InlineData("a\U0001F44D\U0001F3FD", "a.\U0001F44D\U0001F3FD")]
    [InlineData("\U0001F1E8\U0001F1FF\U0001F1E8\U0001F1FF", "\U0001F1E8\U0001F1FF.\U0001F1E8\U0001F1FF")]
    [InlineData("\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467a", "\U0001F468\U0000200D\U0001F469\U0000200D\U0001F467.a")]
    [InlineData("a\U00010400", "a.\U00010400")]
    [InlineData("a\U00002028b", "a.\U00002028.b")]
    [InlineData("a\U00000085b", "a.\U00000085.b")]
    [InlineData("\U00000308a", "\U00000308.a")]
    public void DottedWritesOneDotBetweenEveryTwoCharactersOfEachLineAndKeepsLineBreaksBare(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Dotted, text));
    }

    [Fact]
    public void DottedReplacesALoneHighSurrogateWithTheReplacementCharacterAndPutsDotsAroundIt()
    {
        string text = "a" + '\uD800' + "b";

        Assert.Equal("a.\U0000FFFD.b", CaseConverter.Convert(LetterCase.Dotted, text));
    }

    [Fact]
    public void DottedReplacesALoneLowSurrogateWithTheReplacementCharacterAndPutsDotsAroundIt()
    {
        string text = "a" + '\uDC00' + "b";

        Assert.Equal("a.\U0000FFFD.b", CaseConverter.Convert(LetterCase.Dotted, text));
    }

    [Fact]
    public void DottedReplacesALoneSurrogateNextToALineBreakAndKeepsTheLineBreakBare()
    {
        string text = "a" + '\uD800' + "\nb";

        Assert.Equal("a.\U0000FFFD\nb", CaseConverter.Convert(LetterCase.Dotted, text));
    }

    [Theory]
    [InlineData("a\vb", "a.\v.b")]
    [InlineData("a\fb", "a.\f.b")]
    [InlineData("a\U00002029b", "a.\U00002029.b")]
    [InlineData("a \nb c", "a. \nb. .c")]
    [InlineData("a\n b", "a\n .b")]
    public void DottedPutsDotsAroundWhitespaceThatIsNotALineBreakAndKeepsSpacesNextToLineBreaks(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Dotted, text));
    }

    [Theory]
    [InlineData("\n", "\n")]
    [InlineData("\r", "\r")]
    [InlineData("\r\n", "\r\n")]
    [InlineData("\r\n\r\n", "\r\n\r\n")]
    [InlineData("ab\r\n\r\ncd", "a.b\r\n\r\nc.d")]
    [InlineData("a.\n.b", "a..\n..b")]
    [InlineData("\n\U00000301a", "\n\U00000301.a")]
    [InlineData("ab\r\U00000301a", "a.b\r\U00000301.a")]
    [InlineData("a\t\U00000301", "a.\t.\U00000301")]
    [InlineData("\U0001F44D\U0001F3FD\U0001F44D", "\U0001F44D\U0001F3FD.\U0001F44D")]
    [InlineData("\U0001F1E8\U0001F1FF\U0001F1F8", "\U0001F1E8\U0001F1FF.\U0001F1F8")]
    [InlineData("\U00001100\U00001161\U000011A8a", "\U00001100\U00001161\U000011A8.a")]
    [InlineData("\U000005E9\U000005DC\U000005D5\U000005DD", "\U000005E9.\U000005DC.\U000005D5.\U000005DD")]
    [InlineData("Caf\U000000E9", "C.a.f.\U000000E9")]
    [InlineData("..", "...")]
    public void DottedKeepsLineBreaksBareAndCharactersWholeInUnusualText(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Dotted, text));
    }

    [Fact]
    public void DottedReplacesBrokenCharactersBeforeFindingCharactersSoTheyNeverFormAPair()
    {
        string text = "a" + '\uDC00' + '\uD800' + "b";

        Assert.Equal("a.\U0000FFFD.\U0000FFFD.b", CaseConverter.Convert(LetterCase.Dotted, text));
    }

    [Fact]
    public void DottedReplacesALoneSurrogateAtTheEndOfALineAndKeepsTheLineBreakBare()
    {
        string text = "a" + '\uD800' + "\r\nb" + '\uDC00' + "\nc";

        Assert.Equal("a.\U0000FFFD\r\nb.\U0000FFFD\nc", CaseConverter.Convert(LetterCase.Dotted, text));
    }

    [Fact]
    public void DottedReplacesALoneSurrogateAtTheStartOfALineAndPutsNoDotBeforeIt()
    {
        string text = "a\n" + '\uD800' + "b";

        Assert.Equal("a\n\U0000FFFD.b", CaseConverter.Convert(LetterCase.Dotted, text));
    }

    [Fact]
    public void DottedReplacesALoneSurrogateThatIsTheWholeTextAndAddsNoDot()
    {
        Assert.Equal("\U0000FFFD", CaseConverter.Convert(LetterCase.Dotted, "" + '\uD800'));
    }

    [Theory]
    [InlineData("Hello World", "hello_world")]
    [InlineData("a   b", "a_b")]
    [InlineData("  hello world  ", "hello_world")]
    [InlineData("a\tb", "a_b")]
    [InlineData("a \t\U000000A0 b", "a_b")]
    [InlineData("a\U00003000b", "a_b")]
    [InlineData("a\v\fb", "a_b")]
    [InlineData("a\U00002028b", "a_b")]
    [InlineData("a\U00002029b", "a_b")]
    [InlineData("a\U00000085b", "a_b")]
    [InlineData("a\U0000200Bb", "a\U0000200Bb")]
    [InlineData("a\U0000001Fb", "a\U0000001Fb")]
    [InlineData("a _ b", "a___b")]
    [InlineData("Hello-World.TXT, 42!", "hello-world.txt,_42!")]
    [InlineData("\U000000C0\U000000C9 \U000003A9\U000003A3", "\U000000E0\U000000E9_\U000003C9\U000003C3")]
    [InlineData("\U000024B6 \U0000216B", "\U000024D0_\U0000217B")]
    [InlineData("e\U00000301 X", "e\U00000301_x")]
    [InlineData("a\U0001F44D b", "a\U0001F44D_b")]
    [InlineData("ab  \n  cd", "ab\ncd")]
    [InlineData("a b\r\nc d", "a_b\r\nc_d")]
    [InlineData("a \r\n", "a\r\n")]
    [InlineData("a b\rc", "a_b\rc")]
    [InlineData("a\n   \nb", "a\n\nb")]
    [InlineData("   ", "")]
    [InlineData("", "")]
    [InlineData("hello_world", "hello_world")]
    [InlineData("\U00010400 B", "\U00010428_b")]
    [InlineData("\ta\t", "a")]
    [InlineData("\U000000A0a\U000000A0", "a")]
    [InlineData("HelloWorld", "helloworld")]
    [InlineData("Hello-World", "hello-world")]
    [InlineData("a\U00002003\U00003000 b", "a_b")]
    public void SnakeLowersTheTextAndWritesEveryRunOfBlanksInALineAsOneUnderscore(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Snake, text));
    }

    [Fact]
    public void SnakeLeavesALoneSurrogateAsLowerDoes()
    {
        string text = "A" + '\uD800' + " B";

        Assert.Equal("a" + '\uD800' + "_b", CaseConverter.Convert(LetterCase.Snake, text));
    }

    [Fact]
    public void SnakeLeavesALoneLowSurrogateAsLowerDoes()
    {
        string text = "A" + '\uDC00' + " B";

        Assert.Equal("a" + '\uDC00' + "_b", CaseConverter.Convert(LetterCase.Snake, text));
    }

    [Theory]
    [InlineData("a\r  b", "a\rb")]
    [InlineData("a  \r  b", "a\rb")]
    [InlineData("a\r\n  b  \r\n  c", "a\r\nb\r\nc")]
    [InlineData("  \n  ", "\n")]
    [InlineData("a \n\n b", "a\n\nb")]
    public void SnakeTreatsEveryLineOnItsOwnWhateverTheLineBreakAndKeepsTheLineBreaks(string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(LetterCase.Snake, text));
    }

    [Theory]
    [InlineData("Alternate", "hello", "HeLlO")]
    [InlineData("Double", "Hello", "HHeelllloo")]
    [InlineData("Wide", "abc", "a b c")]
    [InlineData("Dashed", "abc", "a-b-c")]
    [InlineData("Dotted", "abc", "a.b.c")]
    [InlineData("Snake", "Hello World", "hello_world")]
    [InlineData("Reverse", "Hello World", "dlroW olleH")]
    [InlineData("Title", "the LORD of the rings", "The Lord Of The Rings")]
    [InlineData("Sentence", "hELLO world. how ARE you?", "Hello world. How are you?")]
    public void ConvertingTheSameTextTwiceGivesTheSameResult(string letterCaseName, string text, string expected)
    {
        LetterCase letterCase = Enum.Parse<LetterCase>(letterCaseName);

        string first = CaseConverter.Convert(letterCase, text);
        string second = CaseConverter.Convert(letterCase, text);

        Assert.Equal(expected, first);
        Assert.Equal(expected, second);
    }

    [Fact]
    public void AlternateStartsWithUpperAfterACallThatEndedOnAnUpperTurn()
    {
        Assert.Equal("A", CaseConverter.Convert(LetterCase.Alternate, "a"));
        Assert.Equal("Ab", CaseConverter.Convert(LetterCase.Alternate, "ab"));
    }

    [Fact]
    public void SentenceStartsAfreshAfterACallThatEndedInsideASentence()
    {
        Assert.Equal("One", CaseConverter.Convert(LetterCase.Sentence, "one"));
        Assert.Equal("Two", CaseConverter.Convert(LetterCase.Sentence, "two"));
    }

    [Fact]
    public void TitleStartsAfreshAfterACallThatEndedInsideAWord()
    {
        Assert.Equal("X", CaseConverter.Convert(LetterCase.Title, "x"));
        Assert.Equal("Y", CaseConverter.Convert(LetterCase.Title, "y"));
    }

    [Theory]
    [InlineData("Upper", "title", "TITLE")]
    [InlineData("Lower", "TITLE", "title")]
    [InlineData("Title", "iii III", "Iii Iii")]
    [InlineData("Sentence", "III. iii", "Iii. Iii")]
    [InlineData("Swap", "Ii", "iI")]
    [InlineData("Alternate", "II ii", "Ii Ii")]
    [InlineData("Reverse", "II ii", "ii II")]
    [InlineData("Double", "II ii", "IIII  iiii")]
    [InlineData("Wide", "II ii", "I I   i i")]
    [InlineData("Dashed", "II ii", "I-I- -i-i")]
    [InlineData("Dotted", "II ii", "I.I. .i.i")]
    [InlineData("Snake", "II ii", "ii_ii")]
    public void ConversionDoesNotDependOnTheCurrentCulture(string letterCaseName, string text, string expected)
    {
        LetterCase letterCase = Enum.Parse<LetterCase>(letterCaseName);
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            Assert.Equal(expected, CaseConverter.Convert(letterCase, text));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData("Upper")]
    [InlineData("Lower")]
    [InlineData("Title")]
    [InlineData("Sentence")]
    [InlineData("Swap")]
    [InlineData("Alternate")]
    public void WhitespaceIsNeverChanged(string letterCaseName)
    {
        const string text = " \t\U000000A0\U00002003\r\n\r \n";

        Assert.Equal(text, CaseConverter.Convert(Enum.Parse<LetterCase>(letterCaseName), text));
    }

    [Fact]
    public void UpperAndLowerHandleLettersOutsideTheBasicPlane()
    {
        Assert.Equal("\U00010400", CaseConverter.Convert(LetterCase.Upper, "\U00010428"));
        Assert.Equal("\U00010428", CaseConverter.Convert(LetterCase.Lower, "\U00010400"));
    }

    [Fact]
    public void UpperLeavesALoneSurrogateUnchanged()
    {
        string text = "x" + '\uD800' + "y";

        Assert.Equal("X" + '\uD800' + "Y", CaseConverter.Convert(LetterCase.Upper, text));
    }

    [Fact]
    public void LowerLeavesALoneSurrogateUnchanged()
    {
        string text = "X" + '\uD800' + "Y";

        Assert.Equal("x" + '\uD800' + "y", CaseConverter.Convert(LetterCase.Lower, text));
    }

    [Fact]
    public void TitleReplacesALoneSurrogateWithTheReplacementCharacter()
    {
        string text = "x" + '\uD800' + "Y";

        Assert.Equal("X\U0000FFFDy", CaseConverter.Convert(LetterCase.Title, text));
    }

    [Fact]
    public void SentenceReplacesALoneSurrogateWithTheReplacementCharacter()
    {
        string text = "x" + '\uD800' + "Y";

        Assert.Equal("X\U0000FFFDy", CaseConverter.Convert(LetterCase.Sentence, text));
    }

    [Fact]
    public void UpperLeavesALoneLowSurrogateUnchanged()
    {
        string text = "x" + '\uDC00' + "y";

        Assert.Equal("X" + '\uDC00' + "Y", CaseConverter.Convert(LetterCase.Upper, text));
    }

    [Fact]
    public void LowerLeavesALoneLowSurrogateUnchanged()
    {
        string text = "X" + '\uDC00' + "Y";

        Assert.Equal("x" + '\uDC00' + "y", CaseConverter.Convert(LetterCase.Lower, text));
    }

    [Fact]
    public void TitleReplacesALoneLowSurrogateWithTheReplacementCharacter()
    {
        string text = "x" + '\uDC00' + "Y";

        Assert.Equal("X\U0000FFFDy", CaseConverter.Convert(LetterCase.Title, text));
    }

    [Fact]
    public void SentenceReplacesALoneLowSurrogateWithTheReplacementCharacter()
    {
        string text = "x" + '\uDC00' + "Y";

        Assert.Equal("X\U0000FFFDy", CaseConverter.Convert(LetterCase.Sentence, text));
    }

    [Fact]
    public void SentenceStartsOnlyAfterFullStopExclamationMarkOrQuestionMark()
    {
        Assert.Equal("One, two; three: four\U00002026 five", CaseConverter.Convert(LetterCase.Sentence, "one, TWO; three: FOUR\U00002026 five"));
    }

    [Theory]
    [InlineData("Title", "AB\U00010400 \U00010400", "Ab\U00010428 \U00010400")]
    [InlineData("Sentence", "AB\U00010400 \U00010400", "Ab\U00010428 \U00010428")]
    public void TitleAndSentenceLowerLettersOutsideTheBasicPlaneThatAreNotAtAStart(string letterCaseName, string text, string expected)
    {
        Assert.Equal(expected, CaseConverter.Convert(Enum.Parse<LetterCase>(letterCaseName), text));
    }

    [Fact]
    public void ConvertRejectsAnUndefinedCase()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CaseConverter.Convert((LetterCase)999, "text"));
    }
}
