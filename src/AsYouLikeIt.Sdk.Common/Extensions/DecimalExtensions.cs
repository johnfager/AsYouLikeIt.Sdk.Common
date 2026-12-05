
namespace AsYouLikeIt.Sdk.Common.Extensions
{
    using System;

    public static class DecimalExtensions
    {
        /// <summary>
        /// Rounds to 2 decimal places using banker's rounding (<see cref="MidpointRounding.ToEven"/>),
        /// the .NET default: 2.345 becomes 2.34 and 2.355 becomes 2.36.
        /// Use <see cref="RoundTo2(decimal, MidpointRounding)"/> with <see cref="MidpointRounding.AwayFromZero"/>
        /// for the "round half up" rule used on invoices and receipts.
        /// </summary>
        public static decimal RoundTo2(this decimal helper)
        {
            return Math.Round(helper, 2);
        }

        /// <summary>
        /// Rounds to 2 decimal places using the given midpoint rule.
        /// </summary>
        public static decimal RoundTo2(this decimal helper, MidpointRounding mode)
        {
            return Math.Round(helper, 2, mode);
        }

        /// <summary>
        /// Rounds to <paramref name="decimals"/> decimal places using the given midpoint rule
        /// (banker's rounding, <see cref="MidpointRounding.ToEven"/>, by default).
        /// </summary>
        public static decimal RoundTo(this decimal helper, int decimals, MidpointRounding mode = MidpointRounding.ToEven)
        {
            return Math.Round(helper, decimals, mode);
        }

        public static string ToStringLocalizeEnUs(this decimal helper, string format)
        {
            return string.Format(new System.Globalization.CultureInfo("en-US"), "{0:" + format + "}", helper);
        }
    }
}
