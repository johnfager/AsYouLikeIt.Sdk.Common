
namespace AsYouLikeIt.Sdk.Common.Utilities
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    public class RandomGenerator
    {

        #region .ctors

        public RandomGenerator()
        {
        }

        #endregion

        /// <summary>
        /// Returns a string of random upper-case letters A to Z.
        /// </summary>
        public string RandomString(int size)
        {
            return GenerateRandomFromAllowedValues("ABCDEFGHIJKLMNOPQRSTUVWXYZ", size);
        }

        /// <summary>
        /// Returns a random integer that is greater than or equal to <paramref name="min"/> and less than <paramref name="max"/>,
        /// or <paramref name="min"/> when the two are equal.
        /// Uses a cryptographically secure random number generator.
        /// </summary>
        public int RandomNumber(int min, int max)
        {
            if (min == max)
            {
                // System.Random.Next(n, n) returned n; keep that behaviour
                return min;
            }
            return RandomNumberGenerator.GetInt32(min, max);
        }

        public string RandomLetters(int size)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            return GenerateRandomFromAllowedValues(chars, size);
        }


        public string RandomLettersUpper(int size)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            return GenerateRandomFromAllowedValues(chars, size);
        }

        public string RandomAlphaNumeric(int size)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            return GenerateRandomFromAllowedValues(chars, size);
        }


        public string RandomLettersUpperLegibleOnly(int size)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            return GenerateRandomFromAllowedValues(chars, size);
        }

        /// <summary>
        /// Omits confusing characters like o, O and 0, or l and 1.
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        public string RandomAlphaNumericLegibleOnly(int size)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789abcdefghkmnpqrstuvw";
            return GenerateRandomFromAllowedValues(chars, size);
        }

        /// <summary>
        /// Omits confusing characters like o, O and 0, or l and 1.
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        public string RandomPassword()
        {
            return this.RandomPassword(6, 12);
        }

        public string RandomPassword(int maxLength)
        {
            if (maxLength <= 6)
            {
                return this.RandomPassword(maxLength, maxLength);
            }
            // use 6 as the minimum
            return this.RandomPassword(6, maxLength);
        }

        public string RandomPassword(int minLength, int maxLength)
        {
            if (minLength < 4)
            {
                throw new ArgumentException("minLength must be at least 4");
            }
            if (maxLength < minLength)
            {
                throw new ArgumentException("maxLength cannot be less than minLength");
            }
            int size;
            if (minLength == maxLength)
            {
                size = maxLength;
            }
            else
            {
                size = this.RandomNumber(minLength, maxLength + 1); // upper bound is exclusive
            }
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789abcdefghkmnpqrstuvw!@#$%&*-+";
            return GenerateRandomFromAllowedValues(chars, size);
        }

        public string RandomNumeric(int size)
        {
            const string chars = "0123456789";
            return GenerateRandomFromAllowedValues(chars, size);
        }

        public char GetLetterOfAlphabet(int position)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            return Convert.ToChar(chars.Substring(position, 1));
        }

        private string GenerateRandomFromAllowedValues(string allowedValues, int size)
        {
            StringBuilder builder = new StringBuilder();
            int i = 0;
            int alllowLen = allowedValues.Length;

            for (i = 0; i <= size - 1; i++)
            {
                var pos = this.RandomNumber(0, alllowLen);
                builder.Append(allowedValues.Substring(pos, 1));
            }

            var result = builder.ToString();
            return result;
        }
    }
}
