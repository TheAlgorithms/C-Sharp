namespace Algorithms.Numeric;

/// <summary>
///     A perfect cube is an element of algebraic structure that is equal to the cube of another element.
/// </summary>
public static class PerfectCubeChecker
{
    /// <summary>
    ///     Checks if a number is a perfect cube or not.
    /// </summary>
    /// <param name="number">Number to check.</param>
    /// <returns>True if is a perfect cube; False otherwise.</returns>
    public static bool IsPerfectCube(int number)
    {
        if (number < 0)
        {
            number = -number;
        }

        var cubeRoot = Math.Round(Math.Pow(number, 1.0 / 3.0));
        return Math.Abs(cubeRoot * cubeRoot * cubeRoot - number) < 1e-6;
    }

    /// <summary>
    ///     Checks if a number is a perfect cube or not using binary search.
    /// </summary>
    /// <param name="number">Number to check.</param>
    /// <returns>True if is a perfect cube; False otherwise.</returns>
    public static bool IsPerfectCubeBinarySearch(int number)
    {
        // Promote to long so int.MinValue can be negated without overflow.
        long n = number;
        if (n < 0)
        {
            n = -n;
        }

        // 1290 is the largest integer whose cube fits in a 32-bit signed integer
        // (1290^3 = 2146689000; 1291^3 = 2151685171). Larger candidates cannot equal
        // any int, and cubing them can overflow even a 64-bit integer.
        long left = 0;
        long right = Math.Min(n, 1290);
        while (left <= right)
        {
            long mid = left + (right - left) / 2;
            long midCubed = mid * mid * mid;
            if (midCubed == n)
            {
                return true;
            }
            else if (midCubed < n)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return false;
    }
}
