namespace AdventOfCode;

/// <summary>Day 8: Word Pass. Read the pass word out of the extended seed without building the string.</summary>
public sealed class Day08 : ISolution
{
    private const long WardenOffset = 100_000_000_000_000;

    public string Part1(string input) => Password(input, offset: 0);

    public string Part2(string input) => Password(input, WardenOffset);

    private static string Password(string input, long offset)
    {
        var (seed, start, length) = Parse(input);
        var password = new char[length];
        for (var i = 0; i < length; i++)
        {
            password[i] = seed[Character(seed.Length, start + offset + i - 1)];
        }

        return new string(password);
    }

    // Every letter the extension appends is a copy of a letter already in the string, so a position maps back
    // to a shorter string until it lands inside the seed. Each mapping collapses the step count to about its
    // square root, so even a position a hundred trillion letters in takes a handful of hops.
    private static int Character(int seedLength, long position)
    {
        for (var step = Step(seedLength, position); step > 0; step = Step(seedLength, position))
        {
            position = 2 * step - 2 - (position - Length(seedLength, step - 1));
        }

        return (int)position;
    }

    private static long Length(int seedLength, long step) => seedLength + step * (step + 1) / 2;

    private static long Step(int seedLength, long position)
    {
        if (position < seedLength)
        {
            return 0;
        }

        var step = (long)((Math.Sqrt(1 + 8.0 * (position + 1 - seedLength)) - 1) / 2);
        while (Length(seedLength, step) <= position)
        {
            step++;
        }

        while (step > 0 && Length(seedLength, step - 1) > position)
        {
            step--;
        }

        return step;
    }

    private static (string Seed, long Start, int Length) Parse(string input)
    {
        var seed = "";
        long start = 0;
        var length = 0;
        foreach (var line in input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var parts = line.Split(':', StringSplitOptions.TrimEntries);
            switch (parts[0])
            {
                case "Seed":
                    seed = parts[1];
                    break;
                case "Password start":
                    start = long.Parse(parts[1]);
                    break;
                case "Password length":
                    length = int.Parse(parts[1]);
                    break;
            }
        }

        return (seed, start, length);
    }
}
