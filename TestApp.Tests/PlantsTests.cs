using NUnit.Framework;

using System;

namespace TestApp.Tests;

public class PlantsTests
{
    [Test]
    public void Test_GetFastestGrowing_WithEmptyArray_ShouldReturnEmptyString()
    {
        // Arrange
        string[] input = Array.Empty<string>();

        // Act
        string result = Plants.GetFastestGrowing(input);
        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void Test_GetFastestGrowing_WithSinglePlant_ShouldReturnPlant()
    {
        // Arrange
        string[] input = { "plant" };
        string expected = "Plants with 5 letters:" + Environment.NewLine + "plant";

        // Act
        string result = Plants.GetFastestGrowing(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_GetFastestGrowing_WithMultiplePlants_ShouldReturnGroupedPlants()
    {
        // Arrange
        string[] input = { "plant", "fllower", "tree" };
        string expected = "Plants with 4 letters:" + Environment.NewLine + "tree" + Environment.NewLine +
                          "Plants with 5 letters:" + Environment.NewLine + "plant" + Environment.NewLine +
                          "Plants with 7 letters:" + Environment.NewLine + "fllower";

        // Act
        string result = Plants.GetFastestGrowing(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_GetFastestGrowing_WithMixedCasePlants_ShouldBeCaseInsensitive()
    {
        // Arrange
        string[] input = { "pLANt", "fLLoWEr", "TREE" };
        string expected = "Plants with 4 letters:" + Environment.NewLine + "TREE" + Environment.NewLine +
                          "Plants with 5 letters:" + Environment.NewLine + "pLANt" + Environment.NewLine +
                          "Plants with 7 letters:" + Environment.NewLine + "fLLoWEr";

        // Act
        string result = Plants.GetFastestGrowing(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }
}
