namespace advent_of_code._2026.Day04;

internal static class Calculations
{
    public static int Part1(string input)
    {
        var instructionsRequired = 0;

        foreach (var line in input.EnumerateLines())
            instructionsRequired += InstructionsRequired(line);

        return instructionsRequired;
    }

    public static int InstructionsRequired(ReadOnlySpan<char> input)
    {
        // Try increasing instruction lengths
        for (var length = 1; length <= input.Length; length++)
        {
            var valid = true;

            // Compare each position in the current pattern
            for (var i = 0; i < length && valid; i++)
            {
                var color = '?';

                // Compare the same position across all repetitions.
                for (var j = i; j < input.Length; j += length)
                {
                    var current = input[j];

                    // A wildcard in the input can match any pattern color.
                    if (current == '?')
                        continue;

                    if (color == '?')
                    {
                        // We have not yet pinned a patern letter for position i
                        // We pin pattern[i] to input[j]
                        // If input[j] == ? --> This step will repeat next loop
                        color = current;

                        // Since we did not yet pin a character for pattern[i], 
                        // This can not invalidate our current pattern (length)
                        continue;
                    }

                    if (color != current)
                    {
                        // The pinned pattern[i] did not match input[j]
                        // Therefore we need a longer pattern
                        valid = false;
                        break;
                    }
                }
            }

            if (valid)
                return length;
        }

        // Worst case
        return input.Length;
    }

    public static int Part2(string input)
    {
        return InstructionsRequired(input.ReplaceLineEndings(""));
    }
}