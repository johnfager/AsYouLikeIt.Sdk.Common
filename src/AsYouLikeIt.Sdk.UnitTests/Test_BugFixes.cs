using AsYouLikeIt.Sdk.Common;
using AsYouLikeIt.Sdk.Common.Extensions;
using AsYouLikeIt.Sdk.Common.Serialization;
using AsYouLikeIt.Sdk.Common.Utilities;
using AsYouLikeIt.Sdk.Common.Utilities.DateHelpers;

namespace AsYouLikeIt.Sdk.UnitTests
{
    public class Test_BugFixes
    {
        [Fact]
        public void Decrypt_UsesDecryptorDelegate()
        {
            var encryptor = Globals.StringEncryptorDelegate;
            var decryptor = Globals.StringDecryptorDelegate;
            try
            {
                Globals.StringEncryptorDelegate = s => "ENC(" + s + ")";
                Globals.StringDecryptorDelegate = s => "DEC(" + s + ")";

                Assert.Equal("ENC(x)", "x".Encrypt());
                Assert.Equal("DEC(x)", "x".Decrypt());
            }
            finally
            {
                Globals.StringEncryptorDelegate = encryptor;
                Globals.StringDecryptorDelegate = decryptor;
            }
        }

        [Theory]
        [InlineData("ùûüú", "uuuu")]
        [InlineData("ÜÛÙÚ", "UUUU")]
        public void RemoveAccents_MapsUAccentsToU(string input, string expected)
        {
            Assert.Equal(expected, input.RemoveAccents());
        }

        [Theory]
        [InlineData(5, 3, "005")]
        [InlineData(42, 5, "00042")]
        [InlineData(123, 3, "123")]
        public void PadToLength_PadsToTotalLength(int value, int length, string expected)
        {
            Assert.Equal(expected, value.PadToLength(length));
        }

        [Fact]
        public void PadToLength_TooLong_Throws()
        {
            Assert.Throws<FormatException>(() => 1234.PadToLength(3));
        }

        [Fact]
        public void RandomNumeric_ProducesEveryDigit()
        {
            var generator = new RandomGenerator();

            var digits = new HashSet<char>(generator.RandomNumeric(2000));

            Assert.Equal(10, digits.Count);
        }

        [Fact]
        public void RandomString_ProducesOnlyUpperCaseLetters()
        {
            var result = new RandomGenerator().RandomString(2000);

            Assert.All(result, c => Assert.InRange(c, 'A', 'Z'));
            Assert.Contains('Z', result);
        }

        [Fact]
        public void RandomNumber_MinEqualsMax_ReturnsMin()
        {
            Assert.Equal(5, new RandomGenerator().RandomNumber(5, 5));
        }

        [Fact]
        public void RandomPassword_CanReachMaxLength()
        {
            var generator = new RandomGenerator();

            var lengths = Enumerable.Range(0, 500).Select(_ => generator.RandomPassword(6, 8).Length).ToHashSet();

            Assert.Equal(new HashSet<int> { 6, 7, 8 }, lengths);
        }

        [Fact]
        public void GetTermRanges_ThroughInterface_NamedArgumentsMatchImplementation()
        {
            IDatePeriodProvider provider = Month.Provider;
            var start = new DateTime(2024, 1, 15);
            var end = new DateTime(2024, 4, 15);

            var viaInterface = provider.GetTermRanges(start, end, trimIncompleteStartingTerms: true, trimIncompleteEndingTerms: false);
            var viaClass = Month.Provider.GetTermRanges(start, end, trimIncompleteStartingTerms: true, trimIncompleteEndingTerms: false);

            Assert.Equal(viaClass, viaInterface);
            Assert.Equal(new DateTime(2024, 2, 1), viaInterface.First().StartDate);
        }

        [Fact]
        public void GetDistance_NauticalMiles_DiffersFromStatuteMiles()
        {
            var miles = DistanceCalculator.GetDistance(40, -74, 51, 0, DistanceCalculator.DistanceUnitOption.Miles);
            var nautical = DistanceCalculator.GetDistance(40, -74, 51, 0, DistanceCalculator.DistanceUnitOption.NauticalMiles);

            Assert.Equal(miles * 0.8684, nautical, 6);
        }

        [Fact]
        public void GetDistance_LongDistance_MatchesPreviousFormula()
        {
            // value produced by the previous spherical-law-of-cosines implementation
            var miles = DistanceCalculator.GetDistance(40, -74, 51, 0);

            Assert.Equal(3507.7702724320247, miles, 6);
        }

        [Fact]
        public void GetDistance_ShortDistance_IsAccurate()
        {
            // 0.001 degrees of latitude is about 0.0691 statute miles
            var miles = DistanceCalculator.GetDistance(38.8977, -77.0365, 38.8987, -77.0365);

            Assert.Equal(0.0691, miles, 4);
        }

        [Fact]
        public void GetDistance_SamePoint_IsZeroNotNaN()
        {
            var distance = DistanceCalculator.GetDistance(38.8977, -77.0365, 38.8977, -77.0365);

            Assert.False(double.IsNaN(distance));
            Assert.Equal(0, distance, 6);
        }

        [Fact]
        public void StripInvalidXmlCharacters_KeepsCommasAndRemovesControlCharacters()
        {
            Assert.Equal("a,b,c", Format.StripInvalidXmlCharacters("a,b\u0001,c"));
        }

        [Fact]
        public void LeftWithoutBreakingWords_DoesNotTreatLettersNOrTAsWhitespace()
        {
            Assert.Equal("be", "be patient".LeftWithoutBreakingWords(7));
        }

        [Theory]
        [InlineData("abcd", 4, true)]
        [InlineData("abcde", 4, false)]
        [InlineData("ab", 4, false)]
        public void IsValidKeyStrictLowerCaseOnly_RespectsMaxLength(string input, int maxLength, bool expected)
        {
            Assert.Equal(expected, input.IsValidKeyStrictLowerCaseOnly(maxLength));
        }

        [Fact]
        public void SerializeToJson_WithOptions_HonorsIndented()
        {
            var options = Serializer.GetDefaultSerializerOptions();

            var result = Serializer.SerializeToJson(new { A = 1 }, true, options);

            Assert.Contains("\n", result);
            Assert.False(options.WriteIndented);
        }

        [Theory]
        [InlineData(405, "Method not allowed")]
        [InlineData(501, "Not implemented")]
        public void GetStandardMessageFromStatusCode_ReturnsCorrectText(int statusCode, string expected)
        {
            Assert.Equal(expected, Dialog.GetStandardMessageFromStatusCode(statusCode));
        }

        [Fact]
        public void SplitTextFile_ReturnsEachOutputFilePath()
        {
            var dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")));
            try
            {
                var input = Path.Combine(dir.FullName, "data.csv");
                File.WriteAllLines(input, new[] { "h", "1", "2", "3" });

                var outputs = FileSplitter.SplitTextFile(input, hasHeaders: true, maxRows: 2).ToList();

                Assert.Equal(new[]
                {
                    Path.Combine(dir.FullName, "data_0.csv"),
                    Path.Combine(dir.FullName, "data_1.csv"),
                }, outputs);
                Assert.Equal(new[] { "h", "1", "2" }, File.ReadAllLines(outputs[0]));
                Assert.Equal(new[] { "h", "3" }, File.ReadAllLines(outputs[1]));
            }
            finally
            {
                dir.Delete(recursive: true);
            }
        }
    }
}
