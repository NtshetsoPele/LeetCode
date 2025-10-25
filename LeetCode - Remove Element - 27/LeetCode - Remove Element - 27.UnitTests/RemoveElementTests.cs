namespace LeetCode___Remove_Element___27.UnitTests;

public class RemoveElementTests
{
    [Fact]
    public void RemoveElement_RemovesTargetValue_ReturnsCorrectCount()
    {
        // Arrange
        int[] nums = [3, 2, 2, 3];
        const int val = 3;

        // Act
        int firstNonValElementCount = RemoveElement.RemoveElementAttempt1(nums, val);

        // Assert
        Assert.Equal(2, firstNonValElementCount);
        Assert.Contains(2, nums[..firstNonValElementCount]);
        Assert.DoesNotContain(val, nums[..firstNonValElementCount]);
    }

    [Fact]
    public void RemoveElement_NoOccurrences_ReturnsFullLength()
    {
        int[] nums = [1, 2, 3, 4];
        const int val = 5;

        int firstNonValElementCount = RemoveElement.RemoveElementAttempt2(nums, val);

        Assert.Equal(4, firstNonValElementCount);
        Assert.Equal([1, 2, 3, 4], nums[..firstNonValElementCount]);
    }

    [Fact]
    public void RemoveElement_AllOccurrences_ReturnsZero()
    {
        int[] nums = [2, 2, 2];
        const int val = 2;

        int firstNonValElementCount = RemoveElement.RemoveElementAttempt3(nums, val);

        Assert.Equal(0, firstNonValElementCount);
    }
}