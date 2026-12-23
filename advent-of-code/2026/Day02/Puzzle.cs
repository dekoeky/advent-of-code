namespace advent_of_code._2026.Day02;

/// <summary>
/// Year 2026 Day 02 solution.
/// </summary>
/// <seealso href="https://adventofcode.com/2026/day/2"/>
[TestClass]
public class Puzzle
{
    [TestMethod]
    [DataRow("obbvb", 16)]
    [DataRow("roygbv", 11)]
    [DataRow("vbgyor", 30)]
    [DataRow("vvvvvv", 35)]
    public void Part1Examples(string input, int expected)
    {
        // Act
        var result = Calculations.Part1(input);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void Part1Puzzle()
    {
        // Arrange
        var input = Inputs.Puzzle;

        // Act
        var result = Calculations.Part1(input);

        // Assert
        Assert.AreEqual(3415, result);
    }

    [TestMethod]
    [DataRow("rybryb", 32)]
    [DataRow("vrvbvg", 33)]
    [DataRow("groovyyoyo", 55)]
    [DataRow("roygbvroygbvroygbv", 103)]
    public void Part2Examples(string input, int expected)
    {
        // Act
        var result = Calculations.Part2(input);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void Part2Puzzle()
    {
        // Arrange
        var input = Inputs.Puzzle;

        // Act
        var result = Calculations.Part2(input);

        // Assert
        Assert.AreEqual(5467, result);
    }
}