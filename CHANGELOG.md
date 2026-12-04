# Changelog

All notable changes to this package are documented here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Every pull request adds one line under `Unreleased`, in the section that fits: Added, Changed, Deprecated, Removed, Fixed or Security. At release time, `Unreleased` is renamed to the version and date.

## [Unreleased]

### Added
- `.editorconfig` and `.gitattributes` so every source file is UTF-8.
- CI workflow that builds, tests and packs on Linux and Windows for every pull request.
- Automated Claude code review on pull requests.
- `build-and-test` CI job that summarizes the Linux and Windows builds as one required check.
- Pull request template, `CLAUDE.md` review guidelines and this changelog.

### Fixed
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
