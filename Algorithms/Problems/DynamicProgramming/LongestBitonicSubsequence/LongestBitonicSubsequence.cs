namespace Algorithms.Problems.DynamicProgramming;

/// <summary>
///     <para>
///         Longest Bitonic Subsequence is the longest subsequence of a sequence which first increases and then decreases.
///         A sequence is bitonic if it is first strictly increasing and then strictly decreasing. A purely increasing or purely decreasing sequence is also considered bitonic (one of the parts is empty).
///     </para>
///     <para>
///         Wikipedia: https://en.wikipedia.org/wiki/Longest_bitonic_subsequence.
///     </para>
/// </summary>
public static class LongestBitonicSubsequence
{
    /// <summary>
///     Calculates the length of the Longest Bitonic Subsequence.
///     Time complexity is O(n^2) and space complexity is O(n) where n is the length of the input.
/// </summary>
    /// <param name="sequence">Input sequence of integers.</param>
    /// <returns>Length of the longest bitonic subsequence.</returns>
    public static int Calculate(int[] sequence)
    {
        var n = sequence.Length;
        if (n == 0)
        {
            return 0;
        }

        // increasing[i] is the length of the longest strictly increasing subsequence ending at index i.
        var increasing = new int[n];
        for (var i = 0; i < n; i++)
        {
            increasing[i] = 1;
            for (var j = 0; j < i; j++)
            {
                if (sequence[i] > sequence[j] && increasing[i] < increasing[j] + 1)
                {
                    increasing[i] = increasing[j] + 1;
                }
            }
        }

        // decreasing[i] is the length of the longest strictly decreasing subsequence starting at index i.
        var decreasing = new int[n];
        for (var i = n - 1; i >= 0; i--)
        {
            decreasing[i] = 1;
            for (var j = i + 1; j < n; j++)
            {
                if (sequence[i] > sequence[j] && decreasing[i] < decreasing[j] + 1)
                {
                    decreasing[i] = decreasing[j] + 1;
                }
            }
        }

        // Each index i is treated as the peak of the bitonic subsequence.
        var result = 0;
        for (var i = 0; i < n; i++)
        {
            result = Math.Max(result, increasing[i] + decreasing[i] - 1);
        }

        return result;
    }
}
