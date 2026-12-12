namespace AdventOfCode;

/// <summary>Day 12: Unfathomable Workshop. Expand room T eight times, then measure the walk across the finished workshop.</summary>
public sealed class Day12 : ISolution
{
    private const int Up = 0;
    private const int Right = 1;
    private const int Down = 2;
    private const int Left = 3;
    private const int Expansions = 8;

    public string Part1(string input) => Steps(input, Expansions).ToString();

    // Part two only asks you to deliver the supplies once the walk is complete, so there is nothing left to
    // compute; the answer records that the supplies were handed over.
    public string Part2(string input) => "delivered";

    // Every room is a square of the same size with one doorway per side, so a room is fully described by the
    // shortest walk between each pair of its doorways. Expanding a room replaces each cell of its template
    // with a room one level down, and the walk through the larger room is a shortest path over those cells
    // where stepping between neighbours costs one and crossing a cell costs the pair of doorways used.
    /// <summary>Fewest steps from the front door to the receiving department after the given number of expansions.</summary>
    public static long Steps(string input, int expansions)
    {
        var rooms = Parse(input);
        var walks = new Dictionary<char, long[,]>();
        foreach (var room in rooms)
        {
            walks[room.Key] = Walk(room.Value.Mundane);
        }

        for (var level = 0; level <= expansions; level++)
        {
            var expanded = new Dictionary<char, long[,]>();
            foreach (var room in rooms)
            {
                expanded[room.Key] = Expand(room.Value.Template, walks);
            }

            walks = expanded;
        }

        return walks['T'][Left, Right];
    }

    private static long[,] Walk(string[] grid)
    {
        var doors = Doorways(grid);
        var walks = new long[4, 4];
        for (var from = 0; from < 4; from++)
        {
            var distances = new Dictionary<(int Row, int Column), long> { [doors[from]] = 0 };
            var pending = new Queue<(int Row, int Column)>();
            pending.Enqueue(doors[from]);
            while (pending.Count > 0)
            {
                var (row, column) = pending.Dequeue();
                foreach (var (nextRow, nextColumn) in Steps(grid, row, column))
                {
                    if (grid[nextRow][nextColumn] == '.' && distances.TryAdd((nextRow, nextColumn), distances[(row, column)] + 1))
                    {
                        pending.Enqueue((nextRow, nextColumn));
                    }
                }
            }

            for (var to = 0; to < 4; to++)
            {
                walks[from, to] = distances.TryGetValue(doors[to], out var distance) ? distance : long.MaxValue;
            }
        }

        return walks;
    }

    private static long[,] Expand(string[] template, Dictionary<char, long[,]> walks)
    {
        var size = template.Length;
        var expanded = new long[4, 4];
        for (var entry = 0; entry < 4; entry++)
        {
            for (var exit = 0; exit < 4; exit++)
            {
                expanded[entry, exit] = long.MaxValue;
            }
        }

        for (var entry = 0; entry < 4; entry++)
        {
            var best = new long[size, size, 4];
            for (var row = 0; row < size; row++)
            {
                for (var column = 0; column < size; column++)
                {
                    for (var side = 0; side < 4; side++)
                    {
                        best[row, column, side] = long.MaxValue;
                    }
                }
            }

            var pending = new PriorityQueue<(int Row, int Column, int Side), long>();
            foreach (var (row, column) in Wall(size, entry))
            {
                best[row, column, entry] = 0;
                pending.Enqueue((row, column, entry), 0);
            }

            while (pending.TryDequeue(out var at, out var cost))
            {
                if (cost > best[at.Row, at.Column, at.Side])
                {
                    continue;
                }

                var room = walks[template[at.Row][at.Column]];
                for (var exit = 0; exit < 4; exit++)
                {
                    if (room[at.Side, exit] != long.MaxValue)
                    {
                        Relax(best, pending, at.Row, at.Column, exit, cost + room[at.Side, exit]);
                    }
                }

                if (Neighbour(size, at.Row, at.Column, at.Side) is var (nextRow, nextColumn))
                {
                    Relax(best, pending, nextRow, nextColumn, Opposite(at.Side), cost + 1);
                }
            }

            for (var exit = 0; exit < 4; exit++)
            {
                foreach (var (row, column) in Wall(size, exit))
                {
                    expanded[entry, exit] = Math.Min(expanded[entry, exit], best[row, column, exit]);
                }
            }
        }

        return expanded;
    }

    private static void Relax(long[,,] best, PriorityQueue<(int Row, int Column, int Side), long> pending, int row, int column, int side, long cost)
    {
        if (cost < best[row, column, side])
        {
            best[row, column, side] = cost;
            pending.Enqueue((row, column, side), cost);
        }
    }

    private static (int Row, int Column)[] Doorways(string[] grid)
    {
        var size = grid.Length;
        var doors = new (int Row, int Column)[4];
        for (var index = 0; index < size; index++)
        {
            if (grid[index][0] == '.')
            {
                doors[Left] = (index, 0);
            }

            if (grid[index][size - 1] == '.')
            {
                doors[Right] = (index, size - 1);
            }

            if (grid[0][index] == '.')
            {
                doors[Up] = (0, index);
            }

            if (grid[size - 1][index] == '.')
            {
                doors[Down] = (size - 1, index);
            }
        }

        return doors;
    }

    private static IEnumerable<(int Row, int Column)> Wall(int size, int side)
    {
        for (var index = 0; index < size; index++)
        {
            yield return side switch
            {
                Up => (0, index),
                Right => (index, size - 1),
                Down => (size - 1, index),
                _ => (index, 0),
            };
        }
    }

    private static IEnumerable<(int Row, int Column)> Steps(string[] grid, int row, int column)
    {
        if (row > 0)
        {
            yield return (row - 1, column);
        }

        if (row + 1 < grid.Length)
        {
            yield return (row + 1, column);
        }

        if (column > 0)
        {
            yield return (row, column - 1);
        }

        if (column + 1 < grid.Length)
        {
            yield return (row, column + 1);
        }
    }

    private static (int Row, int Column)? Neighbour(int size, int row, int column, int side)
    {
        var (nextRow, nextColumn) = side switch
        {
            Up => (row - 1, column),
            Right => (row, column + 1),
            Down => (row + 1, column),
            _ => (row, column - 1),
        };

        return nextRow >= 0 && nextRow < size && nextColumn >= 0 && nextColumn < size ? (nextRow, nextColumn) : null;
    }

    private static int Opposite(int side) => side switch
    {
        Up => Down,
        Right => Left,
        Down => Up,
        _ => Right,
    };

    private static Dictionary<char, (string[] Template, string[] Mundane)> Parse(string input)
    {
        var rooms = new Dictionary<char, (string[] Template, string[] Mundane)>();
        var lines = input.Replace("\r\n", "\n").Split('\n');
        var index = 0;
        while (index < lines.Length)
        {
            if (!lines[index].StartsWith("Room ", StringComparison.Ordinal))
            {
                index++;
                continue;
            }

            var name = lines[index].Split('"')[1][0];
            index++;
            var cells = new List<string>();
            while (index < lines.Length && !lines[index].StartsWith("Room ", StringComparison.Ordinal))
            {
                if (lines[index].Length > 0)
                {
                    cells.Add(lines[index]);
                }

                index++;
            }

            var size = cells.Count / 2;
            rooms[name] = (cells.GetRange(0, size).ToArray(), cells.GetRange(size, size).ToArray());
        }

        return rooms;
    }
}
