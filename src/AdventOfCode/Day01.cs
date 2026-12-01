namespace AdventOfCode;

/// <summary>Day 1: Dusty Shed. Multiply the three most (part 1) or least (part 2) frequent container IDs.</summary>
public sealed class Day01 : ISolution
{
    public string Part1(string input) =>
        Product(Frequencies(input).OrderByDescending(count => count.Value).ThenBy(count => count.Key));

    public string Part2(string input) =>
        Product(Frequencies(input).OrderBy(count => count.Value).ThenBy(count => count.Key));

    private static Dictionary<int, int> Frequencies(string input)
    {
        var counts = new Dictionary<int, int>();
        foreach (var token in input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            var id = int.Parse(token);
            counts[id] = counts.GetValueOrDefault(id) + 1;
        }

        return counts;
    }

    private static string Product(IEnumerable<KeyValuePair<int, int>> byCount) =>
        byCount.Take(3).Aggregate(1L, (product, count) => product * count.Key).ToString();
}
