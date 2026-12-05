using AsYouLikeIt.Sdk.Common.Utilities;

namespace AsYouLikeIt.Sdk.UnitTests
{
    public class Test_Csv
    {
        [Fact]
        public void CreateCsv_EscapesEmbeddedQuotes()
        {
            var result = Format.CreateCsv(new[] { "a\"b", "c" });

            Assert.Equal("\"a\"\"b\",c", result);
        }

        [Fact]
        public void CreateCsv_QuotesOnlyValuesThatNeedIt()
        {
            var result = Format.CreateCsv(new[] { "x,y", "z" });

            Assert.Equal("\"x,y\",z", result);
        }

        [Fact]
        public void CreateCsv_QuotesValuesWithLineBreaks()
        {
            var result = Format.CreateCsv(new[] { "line1\nline2", "z" });

            Assert.Equal("\"line1\nline2\",z", result);
        }

        [Fact]
        public void CreateCsv_WritesNullAsEmpty()
        {
            var result = Format.CreateCsv(new[] { null, "z" });

            Assert.Equal(",z", result);
        }

        [Fact]
        public void CreateCsv_AlwaysEncapsulate_QuotesEveryValue()
        {
            var result = Format.CreateCsv(new[] { "a", "b" }, ",", "\"", alwaysEncapsulate: true);

            Assert.Equal("\"a\",\"b\"", result);
        }

        [Fact]
        public void CreateCsv_RoundTripsThroughParseCsvRow()
        {
            var values = new[] { "plain", "has,comma", "say \"hi\"" };

            var parsed = Format.ParseCsvRow(Format.CreateCsv(values));

            Assert.Equal(values, parsed);
        }

        [Fact]
        public void ParseSeparatedValuesRow_NoTrim_KeepsValuesAndWhitespace()
        {
            var result = Format.ParseSeparatedValuesRow("a, b ,c", ",", false);

            Assert.Equal(new[] { "a", " b ", "c" }, result);
        }

        [Fact]
        public void ParseSeparatedValuesRow_Trim_TrimsValues()
        {
            var result = Format.ParseSeparatedValuesRow("a, b ,c", ",", true);

            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        [Fact]
        public void ParseCsvRow_KeepsEmptyMiddleField()
        {
            var result = Format.ParseCsvRow("a,,c");

            Assert.Equal(new[] { "a", "", "c" }, result);
        }
    }
}
