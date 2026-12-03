namespace AdventOfCode;

/// <summary>Day 3: Foggy Forest. Count the squares whose four corners are all trees.</summary>
public sealed class Day03 : ISolution
{
    public string Part1(string input) => Count(Parse(input), rotated: false).ToString();

    public string Part2(string input) => Count(Parse(input), rotated: true).ToString();

    private static HashSet<(int X, int Y)> Parse(string input)
    {
        var trees = new HashSet<(int, int)>();
        var rows = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        for (var y = 0; y < rows.Length; y++)
        {
            for (var x = 0; x < rows[y].Length; x++)
            {
                if (rows[y][x] == '#')
                {
                    trees.Add((x, y));
                }
            }
        }

        return trees;
    }

    // Each square is counted once, from its corner whose outgoing edge (a, b) points into the quadrant a > 0, b >= 0.
    private static int Count(HashSet<(int X, int Y)> trees, bool rotated)
    {
        var size = trees.Count == 0 ? 0 : Math.Max(trees.Max(t => t.X), trees.Max(t => t.Y)) + 1;
        var count = 0;
        foreach (var (x, y) in trees)
        {
            for (var a = 1; a < size; a++)
            {
                for (var b = 0; b < (rotated ? size : 1); b++)
                {
                    if (trees.Contains((x + a, y + b))
                        && trees.Contains((x + a - b, y + b + a))
                        && trees.Contains((x - b, y + a)))
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }
}
