using System;
using System.Collections.Generic;

namespace Algorithms.Numeric
{
    /// <summary>
    ///     Decomposes a positive fraction into an Egyptian fraction: a sum of
    ///     distinct unit fractions, using the greedy algorithm of Fibonacci
    ///     and Sylvester. At each step it takes the largest unit fraction
    ///     that does not exceed the remaining value.
    /// </summary>
    public static class EgyptianFraction
    {
        /// <summary>
        ///     Returns the denominators of the unit fractions in the greedy
        ///     Egyptian fraction decomposition of numerator / denominator.
        ///     For example, 2 / 3 = 1 / 2 + 1 / 6, so the result is [2, 6].
        /// </summary>
        /// <param name="numerator">Numerator of the fraction. Must be positive.</param>
        /// <param name="denominator">Denominator of the fraction. Must be positive.</param>
        /// <returns>The denominators of the unit fractions, in increasing order.</returns>
        /// <exception cref="ArgumentException">
        ///     Thrown when the numerator or the denominator is not positive.
        /// </exception>
        public static IReadOnlyList<long> Decompose(long numerator, long denominator)
        {
            if (numerator <= 0)
            {
                throw new ArgumentException("Numerator must be positive.", nameof(numerator));
            }

            if (denominator <= 0)
            {
                throw new ArgumentException("Denominator must be positive.", nameof(denominator));
            }

            var denominators = new List<long>();
            while (numerator > 0)
            {
                var gcd = GreatestCommonDivisor(numerator, denominator);
                numerator /= gcd;
                denominator /= gcd;

                if (numerator == 1)
                {
                    denominators.Add(denominator);
                    break;
                }

                // Smallest unit fraction denominator that does not overshoot:
                // ceil(denominator / numerator).
                var unitDenominator = (denominator + numerator - 1) / numerator;
                denominators.Add(unitDenominator);

                // Subtract 1 / unitDenominator from the remaining fraction.
                numerator = (numerator * unitDenominator) - denominator;
                denominator *= unitDenominator;
            }

            return denominators;
        }

        private static long GreatestCommonDivisor(long a, long b)
        {
            while (b != 0)
            {
                var remainder = a % b;
                a = b;
                b = remainder;
            }

            return a;
        }
    }
}
