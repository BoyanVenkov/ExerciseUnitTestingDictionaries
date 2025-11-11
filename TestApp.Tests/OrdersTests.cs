using System;
using NUnit.Framework;

namespace TestApp.Tests;

public class OrdersTests
{
    [Test]
    public void Test_Order_WithEmptyInput_ShouldReturnEmptyString()
    {
        // Arrange
        string[] input = Array.Empty<string>();

        // Act
        string result = Orders.Order(input);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void Test_Order_WithMultipleOrders_ShouldReturnTotalPrice()
    {
        // Arrange
        string[] input = { "banana 1.2 2.0", "banana 1.4 2.2", "apple 2.30 4.30", "kiwi 7.60 2.3"};
        string expected = "banana -> 5.88" + Environment.NewLine + "apple -> 9.89" + Environment.NewLine + "kiwi -> 17.48";
        // Act
        string result = Orders.Order(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_Order_WithRoundedPrices_ShouldReturnTotalPrice()
    {
        // Arrange
        string[] input = { "banana 1 2", "apple 2 3" };
        string expected = "banana -> 2.00" + Environment.NewLine + "apple -> 6.00";
        // Act
        string result = Orders.Order(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_Order_WithDecimalQuantities_ShouldReturnTotalPrice()
    {
        // Arrange
        string[] input = { "banana 1.20 2.07124564", "apple 1.40 2.2346363" };
        string expected = "banana -> 2.49" + Environment.NewLine + "apple -> 3.13";
        // Act
        string result = Orders.Order(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }
}
