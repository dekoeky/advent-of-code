namespace advent_of_code._2026.Day01;

internal static class Calculations
{
    public static int Part1(string input)
    {
        // Keeps track per ID, the count of occurences
        Dictionary<int, int> counts = [];

        foreach (var line in input.EnumerateLines())
        {
            var id = int.Parse(line);
            counts[id] = counts.GetValueOrDefault(id, 0) + 1;
        }

        int result = 1;

        foreach (var kv in counts.OrderByDescending(k => k.Value).Take(3))
        {
            //Debug.WriteLine($"ID: {kv.Key} -> {kv.Value}");
            //Debug.WriteLine($"Result: {result}");
            result *= kv.Key;
        }

        return result;
    }

    public static int Part2(string input)
    {
        // Keeps track per ID, the count of occurences
        Dictionary<int, int> counts = [];

        foreach (var line in input.EnumerateLines())
        {
            var id = int.Parse(line);
            counts[id] = counts.GetValueOrDefault(id, 0) + 1;
        }

        int result = 1;

        foreach (var kv in counts.OrderBy(k => k.Value).Take(3))
        {
            //Debug.WriteLine($"ID: {kv.Key} -> {kv.Value}");
            //Debug.WriteLine($"Result: {result}");
            result *= kv.Key;
        }

        return result;
    }
}