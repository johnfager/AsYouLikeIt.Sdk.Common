using System.Globalization;
using AsYouLikeIt.Sdk.Common.Extensions;
using AsYouLikeIt.Sdk.Common.Hashing;
using AsYouLikeIt.Sdk.Common.Utilities;
using AsYouLikeIt.Sdk.Common.Utilities.DateHelpers;

namespace AsYouLikeIt.Sdk.UnitTests
{
    /// <summary>
    /// Tests for the 5.0 behaviour changes. Tests that switch CurrentCulture run in their own
    /// collection so they can't affect tests running in parallel.
    /// </summary>
    [Collection(nameof(CultureSensitiveCollection))]
    public class Test_V5Changes
    {
        private class Sample
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        [Serializable]
        private class SerializableSample
        {
            public int Id { get; set; }
        }

        [Fact]
        public void BasicHasher_HashesObjectsAsJson()
        {
            var a = BasicHasher.GetSha256Hash(new Sample { Id = 1, Name = "x" });
            var b = BasicHasher.GetSha256Hash(new Sample { Id = 1, Name = "x" });
            var c = BasicHasher.GetSha256Hash(new Sample { Id = 2, Name = "x" });

            Assert.Equal(a, b);
            Assert.NotEqual(a, c);
            Assert.Equal(64, a.Length);
        }

        [Fact]
        public void BasicHasher_SerializableObject_NoLongerUsesBinaryFormatter()
        {
            // Used to throw NotSupportedException on .NET 8 because BinaryFormatter is disabled.
            var hash = BasicHasher.GetSha256Hash(new SerializableSample { Id = 1 });

            Assert.Equal(64, hash.Length);
        }

        [Fact]
        public void ChecksumHash_HashesObjectsAndBytes()
        {
            Assert.Equal(64, ChecksumHash.GetSHA256Hash(new { A = 1 }).Length);
            Assert.Equal(
                ChecksumHash.GetSHA256Hash("abc"),
                ChecksumHash.GetSHA256Hash(System.Text.Encoding.UTF8.GetBytes("abc")));
        }

        [Fact]
        public void ChecksumHash_KnownSha256OfString()
        {
            Assert.Equal(
                "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad",
                ChecksumHash.GetSHA256Hash("abc"));
        }

        [Fact]
        public void Parser_UsesInvariantCultureByDefault()
        {
            WithCulture("de-DE", () =>
            {
                Assert.True(Parser.TryParseValue<decimal>(null, "1.5", out var value));
                Assert.Equal(1.5m, value);

                Assert.True(Parser.TryParseValue<DateTime>(null, "2024-03-01", out var date));
                Assert.Equal(new DateTime(2024, 3, 1), date);
            });
        }

        [Fact]
        public void Parser_AcceptsAnExplicitCulture()
        {
            Assert.True(Parser.TryParseValue<decimal>(null, "1,5", NumberStyles.Number, new CultureInfo("de-DE"), out var value));
            Assert.Equal(1.5m, value);
        }

        [Fact]
        public void MathEvaluator_UsesInvariantCulture()
        {
            WithCulture("de-DE", () =>
            {
                Assert.Equal(4.5, new MathEvaluator().EvaluateExpression("3.5+1"));
            });
        }

        [Fact]
        public void DateToEndOfDay_IsCultureIndependent()
        {
            WithCulture("de-DE", () =>
            {
                var result = new DateTime(2024, 3, 1, 14, 0, 0).DateToEndOfDay();

                Assert.Equal(new DateTime(2024, 3, 1, 23, 59, 59), result);
            });
        }

        [Fact]
        public void PeriodEnds_IncludeTheWholeLastDay()
        {
            var afternoonOfLastDay = new DateTime(2024, 1, 31, 14, 0, 0);

            Assert.True(afternoonOfLastDay <= Month.Provider.GetEndOfCurrent(afternoonOfLastDay));
            Assert.True(new DateTime(2024, 3, 31, 14, 0, 0) <= Quarter.Provider.GetEndOfCurrent(new DateTime(2024, 3, 31)));
            Assert.True(new DateTime(2024, 12, 31, 14, 0, 0) <= Year.Provider.GetEndOfCurrent(new DateTime(2024, 12, 31)));
            Assert.True(new DateTime(2024, 6, 15, 14, 0, 0) <= Week.Provider.GetEndOfCurrent(new DateTime(2024, 6, 15)));
        }

        [Fact]
        public void PeriodEnds_AreOneTickBeforeNextStart()
        {
            var date = new DateTime(2024, 5, 15);
            IDatePeriodProvider[] providers = { Day.Provider, Week.Provider, Month.Provider, Quarter.Provider, Year.Provider };

            Assert.All(providers, p => Assert.Equal(p.GetStartOfNext(date).AddTicks(-1), p.GetEndOfCurrent(date)));
        }

        [Fact]
        public void YearEnd_DoesNotOverflowAtMaxYear()
        {
            Assert.Equal(DateTime.MaxValue, Year.Provider.GetEndOfCurrent(new DateTime(9999, 6, 1)));
        }

        [Theory]
        [InlineData("2.345", "2.34")]
        [InlineData("2.355", "2.36")]
        public void RoundTo2_DefaultsToBankersRounding(string input, string expected)
        {
            Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), decimal.Parse(input, CultureInfo.InvariantCulture).RoundTo2());
        }

        [Theory]
        [InlineData("2.345", "2.35")]
        [InlineData("-2.345", "-2.35")]
        public void RoundTo2_AwayFromZero_RoundsHalfUp(string input, string expected)
        {
            Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), decimal.Parse(input, CultureInfo.InvariantCulture).RoundTo2(MidpointRounding.AwayFromZero));
        }

        [Fact]
        public void RoundTo_UsesGivenDecimalsAndMode()
        {
            Assert.Equal(1.235m, 1.2345m.RoundTo(3, MidpointRounding.AwayFromZero));
            Assert.Equal(1.234m, 1.2345m.RoundTo(3));
        }

        private static void WithCulture(string name, Action action)
        {
            var previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(name);
                action();
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }
    }

    [CollectionDefinition(nameof(CultureSensitiveCollection), DisableParallelization = true)]
    public class CultureSensitiveCollection
    {
    }
}
