# textcase

Converts the letter case of text on the command line.

## What it does

`textcase` is a command-line tool that converts text from one letter case to another or to snake case, writes it in reverse order, writes each character twice, or puts a space, a hyphen or a dot between its characters.

```
textcase [--quiet] <case> [text]
```

| Case | What it does | Example |
| --- | --- | --- |
| `upper` | every letter upper | `textcase upper "hello world"` gives `HELLO WORLD` |
| `lower` | every letter lower | `textcase lower "Hello WORLD"` gives `hello world` |
| `title` | first letter of every word upper, the rest lower | `textcase title "the LORD of the rings"` gives `The Lord Of The Rings` |
| `sentence` | everything lower, then the first letter of each sentence and each line upper | `textcase sentence "hELLO world. how ARE you?"` gives `Hello world. How are you?` |
| `swap` | every upper-case letter lower, every lower-case letter upper | `textcase swap "Hello World"` gives `hELLO wORLD` |
| `alternate` | the letters in turn upper and lower | `textcase alternate "hello world"` gives `HeLlO wOrLd` |
| `reverse` | the characters of each line in reverse order, letter case unchanged | `textcase reverse "Hello World"` gives `dlroW olleH` |
| `double` | every character of each line written twice, letter case unchanged | `textcase double "Hello"` gives `HHeelllloo` |
| `wide` | one space between every two characters of each line, letter case unchanged | `textcase wide "abc"` gives `a b c` |
| `dashed` | one hyphen between every two characters of each line, letter case unchanged | `textcase dashed "abc"` gives `a-b-c` |
| `dotted` | one dot between every two characters of each line, letter case unchanged | `textcase dotted "abc"` gives `a.b.c` |
| `snake` | every letter lower, each run of blanks one underscore, blanks at the start and end of each line dropped | `textcase snake "Hello World"` gives `hello_world` |

- The text is taken from the command line. Several words without quotes are joined with one space.
- Without text, `textcase` reads standard input to its end, so it works in a pipe: `"some text" | textcase upper`. Piped text keeps its line breaks as they are.
- The result goes to standard output. Text from the command line is followed by a line break.
- The case name and the options may be typed in any letter case: `textcase --VERSION` works like `textcase --version`, `textcase -H` like `textcase -h`, `textcase -Q upper "hi"` like `textcase -q upper "hi"`.
- `textcase --help` or `textcase -h` prints the usage text.
- `textcase --version` prints the name and the version of the tool, for example `textcase 1.0.0`.
- `textcase --quiet <case> [text]` (or `-q`) writes nothing to standard output instead of the converted text; without text it still reads standard input to its end. Errors and exit codes stay as they are, so a script can still tell a good run from a bad one. `--quiet` stands before the case; after the case it is text.
- An unknown case name, an unknown option (an argument before the case that starts with `-` and is not one of the options above), or no case at all, prints a reason and the usage text to the error stream and ends with exit code 2. Success is exit code 0. The reason stays on one line: in the unknown case or option, a line feed is shown as `\n` and a carriage return as `\r`.
- The conversion is the same on every machine; the regional setting plays no part.

Details of title and sentence case:

- Words are separated by whitespace only: `well-known` gives `Well-known`, `don't` gives `Don't`.
- Leading punctuation is skipped and a digit is left alone: `(hello` gives `(Hello`, `3rd` stays `3rd`.
- Circled letters and Roman-numeral characters count as letters: `ⓗello` gives `Ⓗello`.
- In sentence case, `.`, `!` or `?` starts a new sentence only when whitespace follows, so `3.5 apples` and `example.com` stay lower-case.
- Abbreviations are not recognised: `e.g. this` gives `E.g. This`.

Details of swap case:

- Every character that `upper` or `lower` would change is swapped, also circled letters and Roman-numeral characters: `Ⓐ` gives `ⓐ`, `ⅷ` gives `Ⅷ`.
- A letter without a counterpart stays as it is: `ß` stays `ß`.
- The four title-case digraphs (`ǅ`, `ǈ`, `ǋ`, `ǲ`) stay as they are.
- Swapping twice does not always give the original back: `µ` gives `Μ`, which gives `μ`.

Details of alternate case:

- The first letter is upper, the next lower, and so on through the whole text; the sequence does not start again at a word or a line.
- Cased letters take a turn, together with the other characters `upper` or `lower` would change (circled letters, Roman-numeral characters).
- A digit uses up a turn and stays as it is: `ab1cd` gives `Ab1cD`.
- Punctuation, whitespace and letters without case are left as they are and do not count: `a-b c` gives `A-b C`.
- The case of the input plays no part: `HELLO` gives `HeLlO`.
- A letter that cannot take the form its turn asks for stays as it is and still uses up its turn: `straße` gives `StRaße`.

Details of reverse:

- Each line is reversed on its own; the lines keep their order and the line breaks stay where they are.
- A character is what a reader sees as one: a letter with its accents, an emoji with its skin tone and a flag stay whole.
- Letter case is not changed.
- Whitespace inside a line is reversed with it: `" ab"` gives `"ba "`.
- Right-to-left text is reversed in the order it is stored.

Details of double:

- Every character is written twice, spaces and tabs included: `"a b"` gives `"aa  bb"`.
- Line breaks are written once, so the lines stay as many as they were.
- A character is what a reader sees as one: a letter with its accents, an emoji with its skin tone and a flag are written twice as a whole.
- Letter case is not changed.

Details of wide:

- One space goes between every two characters; a space or tab in the text is a character too: `"a b"` gives `"a   b"`.
- No space is added at the start or end of a line, or next to a line break.
- A character is what a reader sees as one: a letter with its accents, an emoji with its skin tone and a flag stay whole.
- Letter case is not changed.

Details of dashed:

- One hyphen goes between every two characters; a space, a tab or a hyphen in the text is a character too: `"a b"` gives `"a- -b"`, `"a-b"` gives `"a---b"`.
- No hyphen is added at the start or end of a line, or next to a line break.
- A character is what a reader sees as one: a letter with its accents, an emoji with its skin tone and a flag stay whole.
- Letter case is not changed.

Details of dotted:

- One dot goes between every two characters; a space, a tab or a dot in the text is a character too: `"a b"` gives `"a. .b"`, `"a.b"` gives `"a...b"`.
- No dot is added at the start or end of a line, or next to a line break.
- A character is what a reader sees as one: a letter with its accents, an emoji with its skin tone and a flag stay whole.
- Letter case is not changed.

Details of snake:

- A blank is a space, a tab or any other blank character except a line break; a run of them, mixed or not, becomes one underscore: `"a \t b"` gives `"a_b"`.
- Blanks at the start and end of each line are dropped; a line of blanks only becomes empty.
- Everything else stays as it is, underscores, hyphens and punctuation included: `"a _ b"` gives `"a___b"`.

`textcase` does not read or write files, does not convert to other code styles such as camelCase or kebab-case (`snake` only lowers the letters and turns spaces into underscores), and does not detect which case a text is in.

## Build and run

Requires the .NET 9 SDK. In the project folder:

```
dotnet build
dotnet test
dotnet run --project src/TextCase -- upper "hello world"
```

Everything after `--` is passed to `textcase`.
