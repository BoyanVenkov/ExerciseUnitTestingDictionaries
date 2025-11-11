using NUnit.Framework;

using System;
using System.Collections.Generic;
using System.Text;

namespace TestApp.Tests;

public class GroupingTests
{
    [Test]
    public void Test_GroupNumbers_WithEmptyList_ShouldReturnEmptyString()
    {
        // Arrange
        List<int> input = new List<int>();

        // Act
        string result = Grouping.GroupNumbers(input);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void Test_GroupNumbers_WithEvenAndOddNumbers_ShouldReturnGroupedString()
    {
        // Arrange
        List<int> input = new List<int>() { 1, 2, 3, 3, 2 };
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Odd numbers: 1, 3, 3");
        sb.AppendLine("Even numbers: 2, 2");
        string expected = sb.ToString().Trim();
        // Act
        string result = Grouping.GroupNumbers(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]
    public void Test_GroupNumbers_WithOnlyEvenNumbers_ShouldReturnGroupedString()
    {
        // Arrange
        List<int> input = new List<int>() { 0, 2, 4, 2 };
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Even numbers: 0, 2, 4, 2");
        string expected = sb.ToString().Trim();
        // Act
        string result = Grouping.GroupNumbers(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]
    public void Test_GroupNumbers_WithOnlyOddNumbers_ShouldReturnGroupedString()
    {
        // Arrange
        List<int> input = new List<int>() { 1, 1, 3, 9, 21 };
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Odd numbers: 1, 1, 3, 9, 21");
        string expected = sb.ToString().Trim();
        // Act
        string result = Grouping.GroupNumbers(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]
    public void Test_GroupNumbers_WithNegativeNumbers_ShouldReturnGroupedString()
    {
        // Arrange
        List<int> input = new List<int>() { -1, -2, -3, -3, -2 };
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Odd numbers: -1, -3, -3");
        sb.AppendLine("Even numbers: -2, -2");
        string expected = sb.ToString().Trim();
        // Act
        string result = Grouping.GroupNumbers(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }
}
