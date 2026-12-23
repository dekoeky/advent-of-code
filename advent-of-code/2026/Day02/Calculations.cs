namespace advent_of_code._2026.Day02;

internal static class Calculations
{
    private const string Pattern = "roygbv";

    public static int Part1(string input)
    {
        var index = 0;
        var distance = 0;

        foreach (var c in input)
        {
            // Always step at least once (for example o -> o means wrap around, not distance=0)
            do
            {
                index++;
                distance++;

                // Wrap around
                if (index >= Pattern.Length)
                    index = 0;
            }
            while (c != Pattern[index]);
        }

        return distance;
    }

    public static int Part2(string input)
    {
        var distance = 0;
        var currentIndex = 0; // First character in the pattern -> 'r'

        Dictionary<char, int> remaining = new(Pattern.Length);

        foreach (var c in input)
            remaining[c] = remaining.GetValueOrDefault(c, 0) + 1;

        // While potential moves left, keep finding the next move
        while (remaining.Count != 0)
            // Try each of the 6 colors,
            // starting with the same color (which is 6 colors further)
            // then trying the color 5 steps futher, then 4, ...
            for (var step = 6; step > 0; step--)
            {
                // The index 'step' steps further
                var i = (currentIndex + step) % 6;
                // The color 'step' steps further
                var c = Pattern[i];

                // If we don't have remaining moves toward this color,
                // try the next one
                if (remaining.TryGetValue(c, out var r) == false) continue;

                // Decrease the remaining moves toward this color
                if (r == 1)
                    remaining.Remove(c);
                else
                    remaining[c]--;

                // Increase the total distance with this step size
                distance += step;
                // Remember the
                currentIndex = i;

                // Stop trying other colors
                break;
            }

        return distance;
    }
}