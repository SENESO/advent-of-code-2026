namespace AdventOfCode;

/// <summary>Day 7: Lava Flows. Solve the location instructions as a linear system and read off one place.</summary>
public sealed class Day07 : ISolution
{
    public string Part1(string input) => Coordinates(input, "SHOVEL");

    public string Part2(string input) => Coordinates(input, "X");

    private static string Coordinates(string input, string name)
    {
        var places = new Places(input);
        return $"{places.Locate(name, horizontal: true)},{places.Locate(name, horizontal: false)}";
    }

    private sealed class Places
    {
        private readonly Dictionary<string, int> index = new(StringComparer.Ordinal);
        private readonly List<(int Place, int X, int Y)> fixedPoints = new();
        private readonly List<(int Place, int From, int DeltaX, int DeltaY)> offsets = new();
        private readonly List<(int Place, int First, int Second)> midpoints = new();

        public Places(string input)
        {
            foreach (var line in input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var place = Id(words[0]);
                if (words[2] == "at")
                {
                    var (x, y) = Pair(words[3]);
                    fixedPoints.Add((place, x, y));
                }
                else if (words[2] == "between")
                {
                    midpoints.Add((place, Id(words[3]), Id(words[5])));
                }
                else
                {
                    var (deltaX, deltaY) = Pair(words[2]);
                    offsets.Add((place, Id(words[4]), deltaX, deltaY));
                }
            }
        }

        // Every coordinate is an exact dyadic rational (halves from the midpoints), so double carries the
        // elimination without rounding and the result lands on a whole number.
        public long Locate(string name, bool horizontal)
        {
            var values = Eliminate(Equations(horizontal));
            return (long)Math.Round(values[index[name]]);
        }

        private List<double[]> Equations(bool horizontal)
        {
            var rows = new List<double[]>();
            foreach (var (place, x, y) in fixedPoints)
            {
                rows.Add(Row([place], [1], horizontal ? x : y));
            }

            foreach (var (place, from, deltaX, deltaY) in offsets)
            {
                rows.Add(Row([place, from], [1, -1], horizontal ? deltaX : deltaY));
            }

            foreach (var (place, first, second) in midpoints)
            {
                rows.Add(Row([place, first, second], [2, -1, -1], 0));
            }

            return rows;
        }

        private double[] Row(int[] columns, double[] coefficients, double value)
        {
            var row = new double[index.Count + 1];
            for (var i = 0; i < columns.Length; i++)
            {
                row[columns[i]] = coefficients[i];
            }

            row[index.Count] = value;
            return row;
        }

        // Gauss-Jordan with partial pivoting; places the instructions never pin down stay at zero.
        private double[] Eliminate(List<double[]> rows)
        {
            var values = new double[index.Count];
            var pivots = new List<int>();
            for (var column = 0; column < index.Count && pivots.Count < rows.Count; column++)
            {
                var best = pivots.Count;
                for (var candidate = best + 1; candidate < rows.Count; candidate++)
                {
                    if (Math.Abs(rows[candidate][column]) > Math.Abs(rows[best][column]))
                    {
                        best = candidate;
                    }
                }

                if (rows[best][column] == 0)
                {
                    continue;
                }

                (rows[pivots.Count], rows[best]) = (rows[best], rows[pivots.Count]);
                var scale = rows[pivots.Count][column];
                for (var i = 0; i < rows.Count; i++)
                {
                    if (i == pivots.Count || rows[i][column] == 0)
                    {
                        continue;
                    }

                    var factor = rows[i][column] / scale;
                    for (var j = column; j <= index.Count; j++)
                    {
                        rows[i][j] -= factor * rows[pivots.Count][j];
                    }
                }

                pivots.Add(column);
            }

            for (var i = 0; i < pivots.Count; i++)
            {
                values[pivots[i]] = rows[i][index.Count] / rows[i][pivots[i]];
            }

            return values;
        }

        private int Id(string name)
        {
            if (!index.TryGetValue(name, out var id))
            {
                index[name] = id = index.Count;
            }

            return id;
        }

        private static (int X, int Y) Pair(string text)
        {
            var parts = text.Split(',');
            return (int.Parse(parts[0]), int.Parse(parts[1]));
        }
    }
}
