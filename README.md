# AsYouLikeIt.Sdk.Common

Everyday .NET helpers: CSV creation and parsing, rounding and math expression evaluation, string, date and number extensions, date period ranges, hashing, and common `Result`, `ApiResponse` and friendly exception types.

Targets .NET Standard 2.1 and .NET 8.

```
dotnet add package AsYouLikeIt.Sdk.Common
```

## Examples

### CSV

```csharp
using AsYouLikeIt.Sdk.Common.Utilities;

var line = Format.CreateCsv(new[] { "Widget", "Blue, large", "Say \"hi\"" });
// Widget,"Blue, large","Say ""hi"""

string[] fields = Format.ParseCsvRow(line);
// [ "Widget", "Blue, large", "Say \"hi\"" ]
```

### Rounding and math

```csharp
using AsYouLikeIt.Sdk.Common.Extensions;
using AsYouLikeIt.Sdk.Common.Utilities;

2.345m.RoundTo2();                                  // 2.34 (banker's rounding, the .NET default)
2.345m.RoundTo2(MidpointRounding.AwayFromZero);     // 2.35
1.2345m.RoundTo(3, MidpointRounding.AwayFromZero);  // 1.235

new MathEvaluator().EvaluateExpression("round2(10 / 3) * 2");  // 6.66
```

### Strings and numbers

```csharp
using AsYouLikeIt.Sdk.Common.Extensions;

"Résumé draft.docx".MakeFileNameSafe();  // Resume-draft.docx
15.PadToLength(5);                       // 00015
42.GetVerbalWord();                      // Forty Two
```

### Date periods

```csharp
using AsYouLikeIt.Sdk.Common.Utilities.DateHelpers;

Month.Provider.GetStartOfCurrent(new DateTime(2024, 2, 10));  // 2024-02-01 00:00:00
Month.Provider.GetEndOfCurrent(new DateTime(2024, 2, 10));    // 2024-02-29 23:59:59.9999999

// Whole months between two dates
var ranges = Month.Provider.GetTermRanges(
    new DateTime(2024, 1, 15), new DateTime(2024, 4, 10),
    trimIncompleteStartingTerms: true, trimIncompleteEndingTerms: true);
// Feb 1 - Feb 29, Mar 1 - Mar 31
```

Numbers and dates are parsed with the invariant culture unless you pass one.

## Changes and releases

See [CHANGELOG.md](CHANGELOG.md) for what changed in each version, and [RELEASING.md](RELEASING.md) for how versions are published.

## License

[Apache 2.0](LICENSE)
