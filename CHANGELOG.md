# Changelog

All notable changes to this package are documented here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Every pull request adds one line under `Unreleased`, in the section that fits: Added, Changed, Deprecated, Removed, Fixed or Security. At release time, `Unreleased` is renamed to the version and date.

## [Unreleased]

### Changed
- Package validation now compares each build with the published 5.0.0 API.

## [5.0.0] - 2026-12-04

### Added
- `.editorconfig` and `.gitattributes` so every source file is UTF-8.
- CI workflow that builds, tests and packs on Linux and Windows for every pull request.
- Automated Claude code review on pull requests.
- `build-and-test` CI job that summarizes the Linux and Windows builds as one required check.
- Pull request template, `CLAUDE.md` review guidelines and this changelog.
- `DecimalExtensions.RoundTo2(MidpointRounding)` and `RoundTo(decimals, MidpointRounding)` overloads. `RoundTo2()` keeps banker's rounding and now documents it.
- `Parser.TryParseValue` and `Parser.ToObject` overloads that take an `IFormatProvider` for culture-specific input.
- A `net8.0` target alongside `netstandard2.1`. On .NET 8 the package no longer depends on `System.Text.Json`.
- XML documentation ships in the package, plus package tags, project URL, an Apache-2.0 license expression and a README with examples.
- Package validation, and a tag-driven release workflow that publishes to nuget.org with trusted publishing. See `RELEASING.md`.

### Changed
- **Breaking:** `Parser` parses numbers and dates with `CultureInfo.InvariantCulture` unless a culture is passed. Before, it used the current culture, so `"1.5"` parsed as 15 on a German machine.
- **Breaking:** `MathEvaluator` parses numbers with `CultureInfo.InvariantCulture`. Before, `"3.5+1"` evaluated to 36 on a German machine.
- **Breaking:** Week, month, quarter and year periods now end on the last tick of their last day (for example 2024-01-31 23:59:59.9999999), matching `DayProvider` and one tick before the next period starts. Before, they ended at midnight at the start of the last day, so times later that day fell outside the period.
- **Breaking:** `BasicHasher` and `ChecksumHash` hash `[Serializable]` objects as UTF-8 JSON instead of `BinaryFormatter` output, and `ChecksumHash` hashes `byte[]` input directly. Hashes of strings are unchanged; hashes of other objects differ from 4.x.
- `ChecksumHash` and `BasicHasher` create algorithms with `MD5.Create()`, `SHA1.Create()` and `SHA256.Create()` instead of the obsolete provider classes, and `HasherRfc2898` names SHA-1 explicitly. Hash values are unchanged, and existing `HasherRfc2898` hashes still verify.
- `DateTimeExtensions.DateToEndOfDay` no longer round-trips through a culture-formatted string, and keeps the `DateTimeKind`.
- **Breaking:** `IDatePeriodProvider.GetTermRanges` now names its trim flags in the same order as `DatePeriodProviderBase` (`trimIncompleteStartingTerms`, then `trimIncompleteEndingTerms`). Positional callers see no change, because the implementation already used this order. Callers that pass these flags by name through the interface now get the flag they name; before, the two were swapped. Code that implements the interface directly should rename its parameters to match.

### Removed
- **Breaking:** `Serializer.SerializeToByteArray` and `Serializer.DeserializeFromByteArray`, which used `BinaryFormatter`. It throws on .NET 8 and later and is unsafe for untrusted data ([Microsoft guidance](https://aka.ms/binaryformatter)). Use JSON serialization instead.
- **Breaking:** `TolerantSerializationBinder`, `SerializationMapping`, `Globals.SerializationMappingFilePath` and `Globals.ResourcesRootDirectory`, which only supported `BinaryFormatter`.
- **Breaking:** `Serializer.SerializeJsonToXml`, which was an unimplemented stub that returned an empty string.

### Fixed
- `StringExtensions.Decrypt` called the encryptor delegate instead of the decryptor.
- `Format.CreateCsv` now escapes embedded quotes, decides quoting per value, quotes values with line breaks, and writes null values as empty.
- `Format.ParseSeparatedValuesRow` with `trim: false` returned every field empty.
- `RemoveAccents` mapped lower-case ù, û, ü and ú to `o`; they now map to `u`.
- `IntegerExtensions.PadToLength` padded to the wrong width (`5.PadToLength(3)` returned `05`).
- `RandomGenerator` never produced the last two allowed characters, `RandomString` could emit `[`, and `RandomPassword` never reached its maximum length. It now uses a cryptographically secure generator.
- `DistanceCalculator` returned statute miles when nautical miles were requested. It now uses the haversine formula, which stays accurate for short distances and returns 0 for identical points on every platform.
- `MathEvaluator`: `%` now has the same precedence as `*` and `/`, `^` is right-associative, and `2--3` and scientific notation such as `1e-3` now evaluate.
- `RegExPatterns.InvalidXmlCharacters` also matched commas, so `StripInvalidXmlCharacters` removed them.
- `LeftWithoutBreakingWords` treated the letters `n` and `t` as whitespace.
- `IsValidKeyStrictLowerCaseOnly` allowed one character more than `maxLength`.
- `Serializer.SerializeToJson(obj, indented, options)` ignored `indented`.
- `FileSplitter.SplitTextFile` returned the same base name for every part instead of each output file path.
- `Dialog.GetStandardMessageFromStatusCode` returned "Not implemented" for 405; it now returns "Method not allowed", and 501 returns "Not implemented".
- `StringExtensions.cs` was saved as Windows-1252, so `RemoveAccents` and `MakeFileNameSafe` did not replace accented characters when built on Linux. The file is now UTF-8.

## 4.0.0.1-beta to 4.0.10.1-beta

Notes carried over from the package description; these prereleases were not tagged in git.

- Extension methods for strings, date times, byte arrays, GUIDs and streams.
- Common `Result` object, friendly exceptions with attached results, and common error detail information.
- `ApiResponse` with a strongly typed `Data` property.
- Type parser for objects and unknown types.
- **Breaking:** file name and blob name safe functions are more accommodating.
- Added `IDateRange` and `DateRange` for date range validation and parsing.
- Serializer settings no longer throw when a property changes after first use.
- Added date period helpers (day, week, month, quarter, year) with tests.
- Debugger display attributes on models.
- **Breaking:** reworked the date helpers and `DateRange` classes.
