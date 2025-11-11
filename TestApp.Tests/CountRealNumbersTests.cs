using NUnit.Framework;

using System;

namespace TestApp.Tests;

public class CountRealNumbersTests
{
    [Test]
    public void Test_Count_WithEmptyArray_ShouldReturnEmptyString()
    {
        // Arrange
        int[] nums = Array.Empty<int>();

        // Act
        string result = CountRealNumbers.Count(nums);

        // Assert
        Assert.That(result, Is.Empty);

    }

    [Test]
    public void Test_Count_WithSingleNumber_ShouldReturnCountString()
    {
        // Arrange
        int[] nums = { 1 };
        // Act
        string result = CountRealNumbers.Count(nums);
        string expected = "1 -> 1";

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_Count_WithMultipleNumbers_ShouldReturnCountString()
    {
        // Arrange
        int[] nums = { 7, 7, 2, 1, 1 };
        // Act
        string result = CountRealNumbers.Count(nums);
        string expected = "1 -> 2" + Environment.NewLine + "2 -> 1" + Environment.NewLine + "7 -> 2";

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_Count_WithNegativeNumbers_ShouldReturnCountString()
    {
        // Arrange
        int[] nums = { -7, -7, -2, -1, -1 };
        // Act
        string result = CountRealNumbers.Count(nums);
        string expected = "-7 -> 2" + Environment.NewLine + "-2 -> 1" + Environment.NewLine + "-1 -> 2";

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_Count_WithZero_ShouldReturnCountString()
    {
        // Arrange
        int[] nums = { 0, 0, 0 };
        // Act
        string result = CountRealNumbers.Count(nums);
        string expected = "0 -> 3";

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }
}
