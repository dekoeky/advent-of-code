namespace advent_of_code._2026.Day05;

internal static class Calculations
{
    public static int Part1(string input)
    {
        var buttons = ParseButtons(input);
        var found = new HashSet<int>(buttons.Length * buttons.Length * buttons.Length);

        for (var a = 0; a < buttons.Length; a++)
            for (var b = 0; b < buttons.Length; b++)
                for (var c = 0; c < buttons.Length; c++)
                {
                    var num = 0;
                    num = PressButton(num, buttons[a]);
                    num = PressButton(num, buttons[b]);
                    num = PressButton(num, buttons[c]);
                    found.Add(num);
                }

        return found.Sum();
    }

    public static int Part2(string input)
    {
        var buttons = ParseButtons(input);
        var found = new HashSet<int>(9999); // 1 -> 9999

        PressAllButtons(found, buttons, 0);

        return found.Sum();
    }

    private static string[] ParseButtons(string input)
        => input.Split(['[', ' ', ']'], StringSplitOptions.RemoveEmptyEntries);

    private static int PressButton(int value, string button, bool limit4digits = false)
    {
        int newValue;

        // [A]: When pressed, appends A to the displayed value.
        // (If the displayed value was 0, it is replaced with A instead.)
        // So, if the screen currently shows 0, pushing[3] once would change the value to 3,
        // and pushing it a second time would change the value to 33.
        if (int.TryParse(button, out var modifier))
            newValue = value * 10 + modifier;

        // [*A]: When pressed, multiplies the displayed value by A.
        // If the screen currently shows 0, pushing[*11] once would leave the value as 0;
        // if the screen currently shows 123, pushing[*11] would change the value to 1353.
        else if (button.StartsWith('*') && int.TryParse(button.AsSpan(1), out modifier))
            newValue = value * modifier;

        // [/ A]: When pressed, divides the displayed value by A, rounded down.
        // If the screen currently shows 118, pushing[/ 7] would change the value to 16;
        // pushing[/ 7] again would change the value to 2.
        else if (button.StartsWith('/') && int.TryParse(button.AsSpan(1), out modifier))
            newValue = value / modifier;

        // [A->B]: When pressed, replaces all instances of A in the displayed value with B.
        // If the screen currently shows 101, pushing[1->8] would change the value to 808.
        // If the screen currently shows 0, pushing[0->8] would change the value to 8.
        else if (button.Contains("->"))
        {
            var a = button[0];
            var b = button[^1];
            var s = value.ToString();
            newValue = int.Parse(s.Replace(a, b));
        }

        // [oct]: When pressed, replaces the displayed value with the digits of its octal representation.
        // If the screen currently shows 123, pushing[oct] would change the value to 173;
        // pushing[oct] a second time would change the value to 255.
        else if (button == "oct")
            newValue = int.Parse(Convert.ToString(value, 8));

        // [bksp]: When pressed, removes the rightmost digit of the displayed value.
        // (If the displayed value only had one digit, the value becomes 0 instead.)
        // If the screen currently shows 26, pushing[bksp] would change the value to 2;
        // pushing[bksp] a second time would change the value to 0,
        // and pushing[bksp] again would leave the value as 0.
        else if (button == "bksp")
            newValue = value / 10;

        else
            throw new InvalidOperationException("Invalid button");

        // Assign the new value only if the 4-digit limit is inactive,
        // or the result is below 4 digit limit
        if (limit4digits && newValue > 9999)
            return value;

        return newValue;
    }

    private static void PressAllButtons(HashSet<int> found, string[] buttons, int value)
    {
        // Smash each button, starting from the given value
        foreach (var button in buttons)
        {
            // See what value is produced
            var newValue = PressButton(value, button, true);

            // If we did not yet see this value, try mashing all the buttons for this value
            if (found.Add(newValue))
                PressAllButtons(found, buttons, newValue);
        }
    }
}