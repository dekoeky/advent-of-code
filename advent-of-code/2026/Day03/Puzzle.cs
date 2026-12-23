namespace advent_of_code._2026.Day03;

/// <summary>
/// Year 2026 Day 03 solution.
/// </summary>
/// <seealso href="https://adventofcode.com/2026/day/3"/>
[TestClass]
public class Puzzle
{
    [TestMethod]
    [DataRow("""
             #...#
             .....
             .....
             .....
             #...#
             """, 1)]
    [DataRow("""
             .#..#
             .....
             .....
             .#..#
             .....
             """, 1)]
    [DataRow("""
             .....
             .....
             .##..
             .##..
             .....
             """, 1)]
    [DataRow("""
             #.###
             .##.#
             ##.##
             .#.#.
             .##.#
             """, 1)]
    [DataRow("""
             #..#
             .##.
             .##.
             #..#
             """, 2)]
    [DataRow("""
             #...#
             .....
             ..#.#
             .....
             #.#.#
             """, 2)]
    [DataRow("""
             #...#..
             .......
             ..#...#
             .......
             #...#..
             .......
             ..#...#
             """, 2)]
    [DataRow("""
             .##..
             .##.#
             .....
             #.##.
             ..##.
             """, 2)]
    [DataRow("""
             #.#.#
             .....
             #.#.#
             .....
             #.#.#
             """, 5)]
    [DataRow("""
             #####
             #####
             #####
             #####
             #####
             """, 30)]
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
        Assert.AreEqual(320, result);
    }

    [TestMethod]
    [DataRow("""
             #...#
             .....
             .....
             .....
             #...#
             """, 1)]
    [DataRow("""
             .#...
             ....#
             .....
             #....
             ...#.
             """, 1)]
    [DataRow("""
             ..#..
             .....
             #...#
             .....
             ..#..
             """, 1)]
    [DataRow("""
             ....#..
             .......
             #......
             .......
             ......#
             .......
             ..#....
             """, 1)]
    [DataRow("""
             #..#..#
             .......
             .......
             #..#..#
             .......
             .......
             #..#..#
             """, 6)]
    [DataRow("""
             ..#....
             ....#..
             .#....#
             ...#...
             #....#.
             ..#....
             ....#..
             """, 6)]
    [DataRow("""
             #.###
             .##.#
             ##.##
             .#.#.
             .##.#
             """, 5)]
    [DataRow("""
             #######
             #######
             #######
             #######
             #######
             #######
             #######
             """, 196)]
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
        Assert.AreEqual(1263, result);
    }
}