using Algorithms.Problems.DynamicProgramming;

namespace Algorithms.Tests.DynamicProgramming;

public class LongestBitonicSubsequenceTests
{
    [TestCase(new int[] {  }, 0)]
    [TestCase(new int[] { 1 }, 1)]
    [TestCase(new int[] { 5 }, 1)]
    [TestCase(new int[] { 1, 2, 3, 4, 5 }, 5)]
    [TestCase(new int[] { 5, 4, 3, 2, 1 }, 5)]
    [TestCase(new int[] { 7, 7, 7, 7 }, 1)]
    [TestCase(new int[] { 2, 2, 1 }, 2)]
    [TestCase(new int[] { 1, 11, 2, 10, 4, 5, 2, 1 }, 6)]
    [TestCase(new int[] { 12, 11, 40, 5, 3, 1 }, 5)]
    [TestCase(new int[] { 0, 8, 4, 12, 2, 10, 6, 14, 1, 9, 5, 13, 3, 11, 7, 15 }, 7)]
    [TestCase(new int[] { 1, 2, 5, 3, 2 }, 5)]
    [TestCase(new int[] { 10, 20, 30 }, 3)]
    [TestCase(new int[] { 30, 20, 10 }, 3)]
    [TestCase(new int[] { 1, 3, 5, 3, 1 }, 5)]
    [TestCase(new int[] { 80, 60, 30, 40, 20, 10 }, 5)]
    [TestCase(new int[] { 10, 10, 10 }, 1)]
    [TestCase(new int[] { 1, 2, 2, 1 }, 3)]
    [TestCase(new int[] { 5, 6, 7, 8, 9, 1 }, 6)]
    [TestCase(new int[] { 1, 5, 2, 4, 3 }, 4)]
    [TestCase(new int[] { 9, 8, 1, 2, 3 }, 3)]
    [TestCase(new int[] { 3, 3, 3, 4 }, 2)]
    public void Calculate_ReturnsCorrectLength(int[] sequence, int expectedLength)
    {
        var result = LongestBitonicSubsequence.Calculate(sequence);
        Assert.That(result, Is.EqualTo(expectedLength));
    }

    [Test]
    public void Calculate_HandlesLargeBitonicMountain()
    {
        const int size = 250;
        var sequence = new int[2 * size];
        for (var i = 0; i < size; i++)
        {
            sequence[i] = i + 1;
        }

        for (var i = 0; i < size; i++)
        {
            sequence[size + i] = size - i;
        }

        // The peak value appears twice, but strict monotonicity allows only one copy.
        var result = LongestBitonicSubsequence.Calculate(sequence);
        Assert.That(result, Is.EqualTo(2 * size - 1));
    }

    [Test]
    public void Calculate_HandlesLargeMonotonicSequences()
    {
        var increasing = new int[100];
        var decreasing = new int[100];
        for (var i = 0; i < 100; i++)
        {
            increasing[i] = i + 1;
            decreasing[i] = 100 - i;
        }

        Assert.That(LongestBitonicSubsequence.Calculate(increasing), Is.EqualTo(100));
        Assert.That(LongestBitonicSubsequence.Calculate(decreasing), Is.EqualTo(100));
    }
}
