# AsYouLikeIt.Sdk.Common

A public .NET utility library (strings, CSV, rounding, math, dates, hashing), published to nuget.org as `AsYouLikeIt.Sdk.Common`. Every public member is a compatibility promise to package consumers.

## Build and test

```
dotnet build -c Release
dotnet test -c Release
```

## Review guidelines

When reviewing a pull request, focus on:

- **Correctness first.** Off-by-one errors, wrong variable used, unescaped regex input, and null handling on public methods.
- **Culture and encoding.** Parsing and formatting numbers or dates must pass an explicit `CultureInfo` (usually `CultureInfo.InvariantCulture`). Source files must be UTF-8.
- **Tests.** Every bug fix needs a test that fails without the fix. New public API needs tests.
- **Public API changes.** Flag any change that removes or renames a public type or member, changes a signature, or changes documented behaviour. Those require a major version bump and a `CHANGELOG.md` entry marked breaking.
- **Security.** No `BinaryFormatter`, no `System.Random` for anything security related, and no new MD5 or SHA1 use for security purposes.
- **Changelog.** User-visible changes need a line under `Unreleased` in `CHANGELOG.md`.

Do not comment on formatting or style unless it hurts readability.
