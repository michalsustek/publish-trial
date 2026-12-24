# Changelog

User-visible changes, newest first.

## v1.0.1 - 2026-12-24

- The README says in its first line what the tool is. The program is unchanged: `textcase --version` still prints `textcase 1.0.0`.

## v1.0.0 - 2026-12-24

- New case `snake`: `textcase snake "Hello World"` prints `hello_world`. Every letter becomes lower case, every run of spaces or other blank characters inside a line becomes one underscore, and blanks at the start and end of a line are dropped; everything else, line breaks included, stays as it is.
- New case `dotted`: `textcase dotted "abc"` prints `a.b.c`. One dot goes between every two characters of each line, spaces and dots in the text included; nothing is added next to a line break, letters keep their case, and accented letters, emoji and flags stay whole.
- Internal: two tests of the command line have clearer names. Nothing changes for the user.
- New case `dashed`: `textcase dashed "abc"` prints `a-b-c`. One hyphen goes between every two characters of each line, spaces and hyphens in the text included; nothing is added next to a line break, letters keep their case, and accented letters, emoji and flags stay whole.
- New case `wide`: `textcase wide "abc"` prints `a b c`. One space goes between every two characters of each line, spaces in the text included; nothing is added next to a line break, letters keep their case, and accented letters, emoji and flags stay whole.
- New option `--quiet` (`-q`): `textcase --quiet upper "hi"` prints nothing instead of the converted text, and still reads standard input to its end when no text is given. Help, version, usage errors and exit codes are unchanged. The option stands before the case; the usage text names it in its first and last line.
- New case `double`: `textcase double "Hello"` prints `HHeelllloo`. Every character of each line is written twice; line breaks stay single, letters keep their case, and accented letters, emoji and flags are doubled whole.
- New case `reverse`: `textcase reverse "Hello World"` prints `dlroW olleH`. Each line is written in reverse order on its own; letters keep their case, and accented letters, emoji and flags stay whole.
- Fixed: title and sentence case raise a circled letter or Roman-numeral character at the start of a word or sentence, instead of skipping it and raising the next letter: `ⓗello world` gives `Ⓗello World`, no longer `ⓗEllo World`.
- Internal: the conversions to swap, alternate, title and sentence case share one loop over the text. Nothing changes for the user.
- Fixed: the reason of a usage error stays on one line when the unknown case or option contains a line break. A line feed is shown as `\n` and a carriage return as `\r`, for example `Unknown case 'up\nper'.`
- Fixed: the options are accepted in any letter case, like the case names: `textcase --Version`, `textcase --HELP` and `textcase -H` work like `--version`, `--help` and `-h` instead of reporting an unknown option.
- Fixed: a first argument that starts with `-` and is not a known option is reported as `Unknown option '<argument>'.` instead of `Unknown case '<argument>'.` (for example `textcase --verson`).
- New option `--version`: `textcase --version` prints `textcase 1.0.0`. The usage text has a fourth line that names the options: `Options: --help (-h), --version`.
- New case `alternate`: `textcase alternate "hello world"` prints `HeLlO wOrLd`. The letters are written in turn upper and lower, starting with upper. A digit uses up a turn; punctuation, whitespace and letters without case do not count.
- New case `swap`: `textcase swap "Hello World"` prints `hELLO wORLD`. Every upper-case letter becomes lower case and every lower-case letter upper case.
- First version of `textcase`: `textcase <case> [text]` converts text to `upper`, `lower`, `title` or `sentence` case. The text comes from the command line or, without text, from standard input; the result goes to standard output. `--help` prints the usage text; a usage error prints a reason and the usage text to the error stream with exit code 2.
