namespace TextCase;

internal static class App
{
    private const int Success = 0;
    private const int UsageFailure = 2;

    internal static int Run(string[] args, TextReader input, TextWriter output, TextWriter error)
    {
        switch (CommandLine.Parse(args))
        {
            case ParseResult.HelpRequest:
                WriteUsage(output);
                return Success;

            case ParseResult.VersionRequest:
                output.WriteLine($"textcase {ToolVersion.Number}");
                return Success;

            case ParseResult.UsageError usageError:
                error.WriteLine(usageError.Reason);
                WriteUsage(error);
                return UsageFailure;

            case ParseResult.Request { Quiet: true } request:
                if (request.Text is null)
                {
                    _ = input.ReadToEnd();
                }

                return Success;

            case ParseResult.Request { Text: { } text } request:
                output.WriteLine(CaseConverter.Convert(request.LetterCase, text));
                return Success;

            case ParseResult.Request request:
                output.Write(CaseConverter.Convert(request.LetterCase, input.ReadToEnd()));
                return Success;

            default:
                throw new InvalidOperationException("CommandLine.Parse returned an unknown result.");
        }
    }

    private static void WriteUsage(TextWriter writer)
    {
        foreach (string line in CommandLine.UsageText.Split('\n'))
        {
            writer.WriteLine(line);
        }
    }
}
