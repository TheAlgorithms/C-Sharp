using System;
using Algorithms.Numeric;
using NUnit.Framework;

namespace Algorithms.Tests.Numeric
{
    [TestFixture]
    public class EgyptianFractionTests
    {
        [TestCase(1, 2, new long[] { 2 })]
        [TestCase(2, 3, new long[] { 2, 6 })]
        [TestCase(3, 4, new long[] { 2, 4 })]
        [TestCase(3, 7, new long[] { 3, 11, 231 })]
        [TestCase(6, 14, new long[] { 3, 11, 231 })]
        public void Decompose_ReturnsExpectedDenominators(long numerator, long denominator, long[] expected)
        {
            var result = EgyptianFraction.Decompose(numerator, denominator);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(0, 2)]
        [TestCase(-1, 2)]
        [TestCase(1, 0)]
        [TestCase(1, -2)]
        public void Decompose_ThrowsForNonPositiveInput(long numerator, long denominator)
        {
            Assert.Throws<ArgumentException>(() => EgyptianFraction.Decompose(numerator, denominator));
        }
    }
}
