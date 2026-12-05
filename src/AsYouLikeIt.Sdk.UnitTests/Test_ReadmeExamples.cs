using AsYouLikeIt.Sdk.Common.Extensions;
using AsYouLikeIt.Sdk.Common.Utilities;
using AsYouLikeIt.Sdk.Common.Utilities.DateHelpers;

namespace AsYouLikeIt.Sdk.UnitTests
{
    /// <summary>
    /// Keeps the examples in README.md honest. Update both together.
    /// </summary>
    public class Test_ReadmeExamples
    {
        [Fact]
        public void Csv()
        {
            var line = Format.CreateCsv(new[] { "Widget", "Blue, large", "Say \"hi\"" });
            Assert.Equal("Widget,\"Blue, large\",\"Say \"\"hi\"\"\"", line);

            Assert.Equal(new[] { "Widget", "Blue, large", "Say \"hi\"" }, Format.ParseCsvRow(line));
        }

        [Fact]
        public void RoundingAndMath()
        {
            Assert.Equal(2.34m, 2.345m.RoundTo2());
            Assert.Equal(2.35m, 2.345m.RoundTo2(MidpointRounding.AwayFromZero));
            Assert.Equal(1.235m, 1.2345m.RoundTo(3, MidpointRounding.AwayFromZero));
            Assert.Equal(6.66, new MathEvaluator().EvaluateExpression("round2(10 / 3) * 2"), 10);
        }

        [Fact]
        public void StringsAndNumbers()
        {
            Assert.Equal("Resume-draft.docx", "Résumé draft.docx".MakeFileNameSafe());
            Assert.Equal("00015", 15.PadToLength(5));
            Assert.Equal("Forty Two", 42.GetVerbalWord());
        }

        [Fact]
        public void DatePeriods()
        {
            Assert.Equal(new DateTime(2024, 2, 1), Month.Provider.GetStartOfCurrent(new DateTime(2024, 2, 10)));
            Assert.Equal(new DateTime(2024, 3, 1).AddTicks(-1), Month.Provider.GetEndOfCurrent(new DateTime(2024, 2, 10)));

            var ranges = Month.Provider.GetTermRanges(
                new DateTime(2024, 1, 15), new DateTime(2024, 4, 10),
                trimIncompleteStartingTerms: true, trimIncompleteEndingTerms: true);

            Assert.Equal(2, ranges.Count);
            Assert.Equal(new DateTime(2024, 2, 1), ranges[0].StartDate);
            Assert.Equal(new DateTime(2024, 3, 1).AddTicks(-1), ranges[0].EndDate);
            Assert.Equal(new DateTime(2024, 3, 1), ranges[1].StartDate);
            Assert.Equal(new DateTime(2024, 4, 1).AddTicks(-1), ranges[1].EndDate);
        }
    }
}
