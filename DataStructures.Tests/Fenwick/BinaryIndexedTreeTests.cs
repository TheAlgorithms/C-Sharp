using DataStructures.Fenwick;

namespace DataStructures.Tests.Fenwick;

[TestFixture]
internal class BinaryIndexedTreeTests
{
    [Test]
    public void GetSum_CreateBITAndRequestSum_ReturnCorrect()
    {
        int[] array = [2, 1, 1, 3, 2, 3, 4, 5, 6, 7, 8, 9];
        var tree = new BinaryIndexedTree(array);
        var expectedSum = 12;

        var resultedSum = tree.GetSum(5);

        resultedSum.Should().Be(expectedSum);
    }

    [Test]
    public void UpdateTree_UpdateTreeAndRequestSum_GetSum()
    {
        int[] array = [2, 1, 1, 3, 2, 3, 4, 5, 6, 7, 8, 9];
        var tree = new BinaryIndexedTree(array);
        var expectedSum = 18;

        array[3] += 6;
        tree.UpdateTree(3, 6);

        var resultedSum = tree.GetSum(5);
        resultedSum.Should().Be(expectedSum);
    }

    [TestCase(1)]
    [TestCase(3)]
    [TestCase(5)]
    public void GetSum_OddLengthArray_ReturnsCorrectPrefixSums(int length)
    {
        var values = Enumerable.Range(1, length).ToArray();
        var tree = new BinaryIndexedTree(values);
        var expectedSum = 0;

        for (var index = 0; index < length; index++)
        {
            expectedSum += values[index];
            tree.GetSum(index).Should().Be(expectedSum);
        }
    }

    [Test]
    public void UpdateTree_LastElementOfOddLengthArray_UpdatesOnlyTheLastPrefix()
    {
        var tree = new BinaryIndexedTree([2, 1, 5]);

        tree.UpdateTree(2, -4);

        tree.GetSum(1).Should().Be(3);
        tree.GetSum(2).Should().Be(4);
    }

    [TestCase(-1)]
    [TestCase(2)]
    public void UpdateTree_IndexOutsideArray_ThrowsArgumentOutOfRangeException(int index)
    {
        var tree = new BinaryIndexedTree([2, 1]);

        Action update = () => tree.UpdateTree(index, 1);

        update.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
    }
}
