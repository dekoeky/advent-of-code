using Xy = (int X, int Y);

namespace advent_of_code._2026.Day03;

internal static class Calculations
{
    private const char TreeSymbol = '#';
    //private const char GroundSymbol = '.';

    public static int Part1(string input)
    {
        var trees = GetTrees(input, out var gridSize);
        var squaresFound = 0;

        foreach (var topLeft in trees)
        {
            // The position of the topleft corner also limits the size of the possible squares
            // Example: TopLeft = (x:1, y:2) and gridSize = 5
            // The y coordinate limits the max square more than the x coordinate
            // max square on this y coordinate = 3
            // By limiting the size of the squares we try to fit we will have less lookups of non-existing coordinates
            var maxSquareSize = gridSize - 1 - Math.Max(topLeft.X, topLeft.Y);
            const int minSquareSize = 1;

            for (var squareSize = minSquareSize; squareSize <= maxSquareSize; squareSize++)
            {
                // Check bottom right first
                var bottomRight = (X: topLeft.X + squareSize, Y: topLeft.Y + squareSize);
                if (!trees.Contains(bottomRight))
                    continue;

                // Check bottom left and top right corners
                var bottomLeft = (topLeft.X, bottomRight.Y);
                if (!trees.Contains(bottomLeft))
                    continue;

                var topRight = (bottomRight.X, topLeft.Y);
                if (!trees.Contains(topRight))
                    continue;

                // All four corners found
                squaresFound++;
            }
        }

        return squaresFound;
    }

    public static int Part2(string input)
    {
        var trees = GetTrees(input, out _);
        var corners = new Xy[4];
        var found = new HashSet<(Xy a, Xy b, Xy c, Xy d)>();

        foreach (var a in trees)
        {
            foreach (var c in trees)
            {
                // Skip identical corners and reversed diagonals.
                if (CompareCorners(a, c) >= 0)
                    continue;

                var dx = c.X - a.X;
                var dy = c.Y - a.Y;

                // The remaining corners must have integer coordinates.
                // Squares with half-integer centers are valid.
                if ((dx - dy) % 2 != 0)
                    continue;

                corners[0] = a;
                corners[2] = c;

                // Calculate the other two corners by rotating
                // the half-diagonal 90 degrees around the center.
                corners[1] = (
                    X: (a.X + c.X - dy) / 2,
                    Y: (a.Y + c.Y + dx) / 2
                );

                corners[3] = (
                    X: (a.X + c.X + dy) / 2,
                    Y: (a.Y + c.Y - dx) / 2
                );

                // All four corners must contain trees.
                if (!trees.Contains(corners[1]))
                    continue;

                if (!trees.Contains(corners[3]))
                    continue;

                // Normalize corner ordering to avoid duplicates.
                corners.Sort(CompareCorners);

                found.Add((
                    corners[0],
                    corners[1],
                    corners[2],
                    corners[3]
                ));
            }
        }

        return found.Count;
    }

    private static HashSet<Xy> GetTrees(ReadOnlySpan<char> input, out int maxSize)
    {
        var y = 0;

        var n = input.Count(TreeSymbol);
        var trees = new HashSet<Xy>(n);

        foreach (var line in input.EnumerateLines())
        {
            for (var x = 0; x < line.Length; x++)
                if (line[x] == TreeSymbol)
                    trees.Add((x, y));

            y++;
        }

        // At this point y = zero-based index of the first non-existing row,
        // or one-based count of rows
        // We assume rows = cols
        maxSize = y;

        return trees;
    }

    private static int CompareCorners(Xy a, Xy b)
    {
        var comparison = a.Y.CompareTo(b.Y);
        return comparison != 0 ? comparison : a.X.CompareTo(b.X);
    }
}