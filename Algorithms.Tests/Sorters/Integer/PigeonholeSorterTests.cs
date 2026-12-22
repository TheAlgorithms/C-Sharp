using Algorithms.Sorters.Integer;
using Algorithms.Tests.Helpers;

namespace Algorithms.Tests.Sorters.Integer;

public static class PigeonholeSorterTests
{
    [Test]
    public static void SortsNonEmptyArray(
        [Random(1, 10000, 100, Distinct = true)]
        int n)
    {
        // Arrange
        var sorter = new PigeonholeSorter();
        var (correctArray, testArray) = RandomHelper.GetArrays(n);

        // Act
        sorter.Sort(testArray);
        Array.Sort(correctArray);

        // Assert
        Assert.That(testArray, Is.EqualTo(correctArray));
    }

    [Test]
    public static void SortsEmptyArray()
    {
        // Arrange
        var sorter = new PigeonholeSorter();
        var (correctArray, testArray) = RandomHelper.GetArrays(0);

        // Act
        sorter.Sort(testArray);
        Array.Sort(correctArray);

        // Assert
        Assert.That(testArray, Is.Empty);
    }

    [Test]
    public static void SortsArrayWithNegativeValuesAndDuplicates()
    {
        // Arrange
        var sorter = new PigeonholeSorter();
        var array = new[] { 4, -3, 7, -3, 0, 4, -10, 7, 1 };
        var expected = new[] { -10, -3, -3, 0, 1, 4, 4, 7, 7 };

        // Act
        sorter.Sort(array);

        // Assert
        Assert.That(array, Is.EqualTo(expected));
    }
}
