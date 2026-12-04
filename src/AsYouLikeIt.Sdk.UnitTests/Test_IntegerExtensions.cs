using AsYouLikeIt.Sdk.Common.Extensions;
using Xunit.Abstractions;

namespace AsYouLikeIt.Sdk.UnitTests
{
    /// <summary>
    /// PadToLength should always return exactly <c>length</c> characters, padded with leading zeros:
    /// 1 -> 00001, 15 -> 00015, 100 -> 00100 for a length of 5.
    ///
    /// The old implementation passed the number of zeros needed to <see cref="string.PadLeft(int, char)"/>,
    /// but PadLeft's first argument is the total width of the result, so the output came up short
    /// (1 -> 0001, 15 -> 015, 100 -> 100). The fix passes <c>length</c> as the total width.
    ///
    /// Run these tests with detailed output to see the values, for example:
    /// dotnet test --filter Test_IntegerExtensions --logger "console;verbosity=detailed"
    /// </summary>
    public class Test_IntegerExtensions
    {
        private readonly ITestOutputHelper _output;

        public Test_IntegerExtensions(ITestOutputHelper output)
        {
            _output = output;
        }

        [Theory]
        [InlineData(1, 5, "00001")]
        [InlineData(15, 5, "00015")]
        [InlineData(100, 5, "00100")]
        [InlineData(42, 5, "00042")]
        [InlineData(12345, 5, "12345")]
        [InlineData(0, 3, "000")]
        [InlineData(5, 3, "005")]
        [InlineData(7, 1, "7")]
        public void PadToLength_ReturnsExactlyLengthCharacters(int value, int length, string expected)
        {
            var result = value.PadToLength(length);

            // The old code's result, for comparison: PadLeft(length - digits) treated the zero count as the total width.
            var digits = value.ToString();
            var oldResult = digits.PadLeft(length - digits.Length, '0');
            _output.WriteLine($"{value}.PadToLength({length}) = \"{result}\"   (old code returned \"{oldResult}\")");

            Assert.Equal(expected, result);
            Assert.Equal(length, result.Length);
        }

        [Theory]
        [InlineData(123456, 5)]
        [InlineData(1234, 3)]
        public void PadToLength_ValueLongerThanLength_Throws(int value, int length)
        {
            var ex = Assert.Throws<FormatException>(() => value.PadToLength(length));

            _output.WriteLine($"{value}.PadToLength({length}) threw: {ex.Message}");
        }

        [Fact]
        public void PadToLength_PrintsATableOfOutputs()
        {
            // Not an assertion-heavy test: prints a table so the outputs can be eyeballed.
            var values = new[] { 0, 1, 9, 15, 99, 100, 999, 1000, 12345 };

            _output.WriteLine("value  -> PadToLength(5)");
            foreach (var value in values)
            {
                var result = value.PadToLength(5);
                _output.WriteLine($"{value,6} -> {result}");
                Assert.Equal(5, result.Length);
            }
        }

        [Theory]
        [InlineData(5, 10, 5)]
        [InlineData(0, 10, 10)]
        [InlineData(-3, 10, 10)]
        public void DefaultIfIsNegativeOrZero_ReturnsDefaultOnlyWhenNotPositive(int value, int defaultValue, int expected)
        {
            var result = value.DefaultIfIsNegativeOrZero(defaultValue);

            _output.WriteLine($"{value}.DefaultIfIsNegativeOrZero({defaultValue}) = {result}");
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(0, "Zero")]
        [InlineData(7, "Seven")]
        [InlineData(15, "Fifteen")]
        [InlineData(42, "Forty Two")]
        [InlineData(100, "One Hundred")]
        [InlineData(115, "One Hundred and Fifteen")]
        [InlineData(1005, "One Thousand and Five")]
        [InlineData(2500, "Two Thousand, Five Hundred")]
        public void GetVerbalWord_ReturnsEnglishWords(int value, string expected)
        {
            var result = value.GetVerbalWord();

            _output.WriteLine($"{value}.GetVerbalWord() = \"{result}\"");
            Assert.Equal(expected, result);
        }
    }
}
