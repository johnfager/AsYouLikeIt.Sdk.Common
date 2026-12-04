using AsYouLikeIt.Sdk.Common.Utilities;

namespace AsYouLikeIt.Sdk.UnitTests
{
    public class Test_MathEvaluator
    {
        [Theory]
        [InlineData("1+2*3", 7)]
        [InlineData("10%3*2", 2)]   // % binds like * and /, left to right
        [InlineData("10*3%4", 2)]
        [InlineData("2^3^2", 512)]  // ^ is right-associative
        [InlineData("8/2/2", 2)]
        [InlineData("5-3-1", 1)]
        [InlineData("2--3", 5)]
        [InlineData("2*-3", -6)]
        [InlineData("1e-3+1", 1.001)]
        [InlineData("2.5E+2", 250)]
        [InlineData("round2(1/3)", 0.33)]
        public void EvaluateExpression_ReturnsExpectedValue(string expression, double expected)
        {
            var result = new MathEvaluator().EvaluateExpression(expression);

            Assert.Equal(expected, result, 10);
        }

        [Fact]
        public void EvaluateExpression_DoubledPercentPlaceholder_UsesDynamicHandler()
        {
            var evaluator = new MathEvaluator((string expression, out string value) =>
            {
                value = expression == "%%price%%" ? "4" : null;
                return value != null;
            });

            var result = evaluator.EvaluateExpression("%%price%%*2");

            Assert.Equal(8, result);
        }

        [Fact]
        public void EvaluateExpression_UnbalancedParentheses_Throws()
        {
            Assert.Throws<FormatException>(() => new MathEvaluator().EvaluateExpression("(1+2"));
        }
    }
}
