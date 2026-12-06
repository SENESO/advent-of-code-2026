namespace AdventOfCode;

/// <summary>Day 6: Obscured Airfield. Rebuild the square grid of lights from its wire list and place it in coordinates.</summary>
public sealed class Day06 : ISolution
{
    private static readonly (int X, int Y)[] Anchors = [(47, 30), (29, 59), (56, 35)];

    public string Part1(string input)
    {
        var (side, lights) = Build(input);
        var middle = (X: side / 2, Y: side / 2);
        return lights.Single(light => light.Value == middle).Key.ToString();
    }

    public string Part2(string input) => Place(input, Anchors, 2026);

    /// <summary>Coordinates of the light with <paramref name="id"/> once lights 1, 2 and 3 sit at <paramref name="anchors"/>.</summary>
    public string Place(string input, (int X, int Y)[] anchors, int id)
    {
        var (_, lights) = Build(input);
        foreach (var symmetry in Symmetries())
        {
            var offset = (X: anchors[0].X - symmetry(lights[1]).X, Y: anchors[0].Y - symmetry(lights[1]).Y);
            if (Moved(symmetry(lights[2]), offset) == anchors[1] && Moved(symmetry(lights[3]), offset) == anchors[2])
            {
                var placed = Moved(symmetry(lights[id]), offset);
                return $"{placed.X},{placed.Y}";
            }
        }

        throw new InvalidOperationException("no orientation puts lights 1, 2 and 3 at the given coordinates");
    }

    // The wires form a square grid, so the lights with two wires are its corners. Distances from one corner
    // and from a corner across the grid give every light's row and column.
    private static (int Side, Dictionary<int, (int X, int Y)> Lights) Build(string input)
    {
        var wires = Parse(input);
        var side = (int)Math.Sqrt(wires.Count);
        var corner = wires.Keys.First(id => wires[id].Count == 2);
        var origin = Distances(wires, corner);
        foreach (var across in origin.Keys.Where(id => origin[id] == side - 1))
        {
            if (Layout(wires, origin, Distances(wires, across), side) is { } lights)
            {
                return (side, lights);
            }
        }

        throw new InvalidOperationException("the wire list does not unfold into a square grid");
    }

    private static Dictionary<int, (int X, int Y)>? Layout(
        Dictionary<int, HashSet<int>> wires,
        Dictionary<int, int> origin,
        Dictionary<int, int> across,
        int side)
    {
        var lights = new Dictionary<int, (int X, int Y)>();
        var taken = new HashSet<(int X, int Y)>();
        foreach (var id in wires.Keys)
        {
            var diagonal = origin[id] + across[id] - (side - 1);
            if (diagonal % 2 != 0)
            {
                return null;
            }

            var (x, y) = (diagonal / 2, origin[id] - diagonal / 2);
            if (x < 0 || x >= side || y < 0 || y >= side || !taken.Add((x, y)))
            {
                return null;
            }

            lights[id] = (x, y);
        }

        return lights;
    }

    private static IEnumerable<Func<(int X, int Y), (int X, int Y)>> Symmetries()
    {
        for (var swapped = 0; swapped < 2; swapped++)
        {
            for (var flipX = -1; flipX <= 1; flipX += 2)
            {
                for (var flipY = -1; flipY <= 1; flipY += 2)
                {
                    var (swap, x, y) = (swapped == 1, flipX, flipY);
                    yield return swap
                        ? point => (x * point.Y, y * point.X)
                        : point => (x * point.X, y * point.Y);
                }
            }
        }
    }

    private static (int X, int Y) Moved((int X, int Y) point, (int X, int Y) offset) =>
        (point.X + offset.X, point.Y + offset.Y);

    private static Dictionary<int, HashSet<int>> Parse(string input)
    {
        var wires = new Dictionary<int, HashSet<int>>();
        foreach (var line in input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var parts = line.Split('-');
            var id = int.Parse(parts[0]);
            foreach (var other in parts[1].Split(','))
            {
                Connect(wires, id, int.Parse(other));
            }
        }

        return wires;
    }

    private static void Connect(Dictionary<int, HashSet<int>> wires, int from, int to)
    {
        Add(wires, from, to);
        Add(wires, to, from);

        static void Add(Dictionary<int, HashSet<int>> wires, int from, int to)
        {
            if (!wires.TryGetValue(from, out var sockets))
            {
                wires[from] = sockets = [];
            }

            sockets.Add(to);
        }
    }

    private static Dictionary<int, int> Distances(Dictionary<int, HashSet<int>> wires, int start)
    {
        var distance = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>([start]);
        while (queue.Count > 0)
        {
            var id = queue.Dequeue();
            foreach (var next in wires[id])
            {
                if (!distance.ContainsKey(next))
                {
                    distance[next] = distance[id] + 1;
                    queue.Enqueue(next);
                }
            }
        }

        return distance;
    }
}
