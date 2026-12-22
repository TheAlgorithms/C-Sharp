namespace Algorithms.Sorters.Integer;

/// <summary>
///     Pigeonhole sort is an integer sorting algorithm that works by placing each element into the
///     "pigeonhole" corresponding to its value and then collecting the holes in order. It is useful when
///     the number of elements and the range of possible key values are of the same order of magnitude.
/// </summary>
public class PigeonholeSorter : IIntegerSorter
{
    /// <summary>
    ///     <para>
    ///         Sorts input array using pigeonhole sort algorithm.
    ///     </para>
    ///     <para>
    ///         Time complexity: O(n + k), where k is the range of the key values (max - min + 1).
    ///     </para>
    ///     <para>
    ///         Space complexity: O(n + k), where k is the range of the key values (max - min + 1).
    ///     </para>
    /// </summary>
    /// <param name="array">Input array.</param>
    public void Sort(int[] array)
    {
        if (array.Length == 0)
        {
            return;
        }

        var min = array.Min();
        var max = array.Max();
        var holes = new int[max - min + 1];

        foreach (var value in array)
        {
            holes[value - min]++;
        }

        var index = 0;
        for (var i = 0; i < holes.Length; i++)
        {
            while (holes[i] > 0)
            {
                array[index++] = i + min;
                holes[i]--;
            }
        }
    }
}
