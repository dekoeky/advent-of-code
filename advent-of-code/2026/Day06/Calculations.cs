namespace advent_of_code._2026.Day06;

internal static class Calculations
{
    public static int Part1(string input)
    {
        var connections = GetConnections(input);

        var toBeRemoved = new List<int>();

        while (connections.Count > 1)
        {
            toBeRemoved.Clear();

            // Find all ids with less than 4 connections (so outer ring)
            foreach (var kv in connections)
                if (kv.Value.Count < 4)
                    toBeRemoved.Add(kv.Key);

            // Remove outer ring connections
            foreach (var id in toBeRemoved)
            {
                foreach (var neighbor in connections[id])
                    connections[neighbor].Remove(id);

                connections.Remove(id);
            }
        }

        return connections.Keys.Single();
    }

    private static Dictionary<int, HashSet<int>> GetConnections(string input)
    {
        Dictionary<int, HashSet<int>> connections = [];

        foreach (var line in input.EnumerateLines())
        {
            var i = line.IndexOf('-');
            var left = line[..i];
            var right = line[(i + 1)..];
            int a = int.Parse(left);
            int b;

            while ((i = right.IndexOf(',')) != -1)
            {
                // Grab the first number on the right
                b = int.Parse(right[..i]);

                // Link (both directions)
                Link(a, b);

                // grab the next part
                right = right[(i + 1)..];
            }

            b = int.Parse(right);
            Link(a, b);
        }

        return connections;


        void Link(int a, int b)
        {
            if (connections.TryGetValue(a, out var aConnections))
                aConnections.Add(b);
            else
                connections.Add(a, [b]);

            if (connections.TryGetValue(b, out var bConnections))
                bConnections.Add(a);
            else
                connections.Add(b, [a]);
        }
    }

    public static int Part2(string input)
    {
        Assert.Inconclusive();
        throw new NotImplementedException();
    }
}