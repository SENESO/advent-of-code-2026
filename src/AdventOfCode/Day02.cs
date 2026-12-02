namespace AdventOfCode;

/// <summary>Day 2: Fulminating Farmland. Total distance a robot travels along a repeating six-color track.</summary>
public sealed class Day02 : ISolution
{
    private const string Track = "roygbv";

    public string Part1(string input)
    {
        var position = 0;
        var total = 0;
        foreach (var color in input)
        {
            var next = Track.IndexOf(color);
            total += Distance(position, next);
            position = next;
        }

        return total.ToString();
    }

    public string Part2(string input)
    {
        var remaining = new int[Track.Length];
        foreach (var color in input)
        {
            remaining[Track.IndexOf(color)]++;
        }

        var position = 0;
        var total = 0;
        for (var step = 0; step < input.Length; step++)
        {
            var next = Enumerable.Range(0, remaining.Length)
                .Where(color => remaining[color] > 0)
                .MaxBy(color => Distance(position, color));
            remaining[next]--;
            total += Distance(position, next);
            position = next;
        }

        return total.ToString();
    }

    private static int Distance(int from, int to) => (to - from + Track.Length - 1) % Track.Length + 1;
}
