using System.Numerics;

namespace AdventOfCode;

/// <summary>Day 10: Icy Expanse. Send every robot to a shelter of its own for the fewest instructions.</summary>
public sealed class Day10 : ISolution
{
    private static readonly int[] RowStep = { -1, 1, 0, 0 };
    private static readonly int[] ColumnStep = { 0, 0, -1, 1 };

    public string Part1(string input)
    {
        long product = 1;
        foreach (var region in Regions(input))
        {
            product *= Instructions(region);
        }

        return product.ToString();
    }

    public string Part2(string input)
    {
        long product = 1;
        foreach (var region in Regions(input))
        {
            product *= Broadcast(region);
        }

        return product.ToString();
    }

    // One instruction reaches every robot at once, so the search runs over whole formations. Robots are
    // interchangeable, which lets a formation be stored as its sorted positions, and the distance each robot
    // still has to walk to a shelter says how short the rest of the broadcast can possibly be.
    private static long Broadcast(string[] rows)
    {
        var width = rows[0].Length;
        var open = new bool[rows.Length * width];
        var shelters = new List<int>();
        var robots = new List<int>();
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < width; column++)
            {
                var cell = row * width + column;
                var tile = rows[row][column];
                open[cell] = tile != '#';
                if (tile == 'S')
                {
                    shelters.Add(cell);
                }
                else if (tile == '@')
                {
                    robots.Add(cell);
                }
            }
        }

        var distance = ShelterDistance(open, shelters, width);
        var start = robots.ToArray();
        Array.Sort(start);
        var best = new Dictionary<string, int> { [Key(start)] = 0 };
        var queue = new PriorityQueue<(int[] Positions, int Steps), int>();
        queue.Enqueue((start, 0), Remaining(start, distance));
        while (queue.TryDequeue(out var node, out _))
        {
            var (positions, steps) = node;
            var key = Key(positions);
            if (best[key] < steps)
            {
                continue;
            }

            var left = Remaining(positions, distance);
            if (left == 0)
            {
                return steps;
            }

            for (var direction = 0; direction < 4; direction++)
            {
                var next = Advance(positions, direction, open, width, rows.Length);
                if (next is null)
                {
                    continue;
                }

                var nextKey = Key(next);
                if (best.TryGetValue(nextKey, out var earlier) && earlier <= steps + 1)
                {
                    continue;
                }

                best[nextKey] = steps + 1;
                queue.Enqueue((next, steps + 1), steps + 1 + Remaining(next, distance));
            }
        }

        throw new InvalidOperationException("the robots cannot all reach a shelter");
    }

    private static int[] ShelterDistance(bool[] open, List<int> shelters, int width)
    {
        var distance = new int[open.Length];
        Array.Fill(distance, -1);
        var queue = new Queue<int>();
        foreach (var shelter in shelters)
        {
            distance[shelter] = 0;
            queue.Enqueue(shelter);
        }

        while (queue.Count > 0)
        {
            var cell = queue.Dequeue();
            var row = cell / width;
            var column = cell % width;
            for (var direction = 0; direction < 4; direction++)
            {
                var nextRow = row + RowStep[direction];
                var nextColumn = column + ColumnStep[direction];
                if (nextRow < 0 || nextColumn < 0 || nextColumn >= width)
                {
                    continue;
                }

                var next = nextRow * width + nextColumn;
                if (next >= open.Length || !open[next] || distance[next] >= 0)
                {
                    continue;
                }

                distance[next] = distance[cell] + 1;
                queue.Enqueue(next);
            }
        }

        return distance;
    }

    private static int Remaining(int[] positions, int[] distance)
    {
        var longest = 0;
        foreach (var position in positions)
        {
            longest = Math.Max(longest, distance[position]);
        }

        return longest;
    }

    private static int[]? Advance(int[] positions, int direction, bool[] open, int width, int height)
    {
        var count = positions.Length;
        var occupant = new int[open.Length];
        Array.Fill(occupant, -1);
        for (var i = 0; i < count; i++)
        {
            occupant[positions[i]] = i;
        }

        var target = new int[count];
        var moving = new bool[count];
        for (var i = 0; i < count; i++)
        {
            var row = positions[i] / width + RowStep[direction];
            var column = positions[i] % width + ColumnStep[direction];
            var next = row < 0 || row >= height || column < 0 || column >= width ? -1 : row * width + column;
            target[i] = next >= 0 && open[next] ? next : -1;
            moving[i] = target[i] >= 0;
        }

        for (var changed = true; changed;)
        {
            changed = false;
            for (var i = 0; i < count; i++)
            {
                if (!moving[i])
                {
                    continue;
                }

                var ahead = target[i];
                var other = occupant[ahead];
                if (other >= 0 && !moving[other])
                {
                    moving[i] = false;
                    changed = true;
                }

                for (var j = i + 1; j < count; j++)
                {
                    if (moving[j] && target[j] == ahead)
                    {
                        moving[i] = false;
                        moving[j] = false;
                        changed = true;
                    }
                }
            }
        }

        var any = false;
        var moved = new int[count];
        for (var i = 0; i < count; i++)
        {
            moved[i] = moving[i] ? target[i] : positions[i];
            any |= moving[i];
        }

        if (!any)
        {
            return null;
        }

        Array.Sort(moved);
        return moved;
    }

    private static string Key(int[] positions)
    {
        var chars = new char[positions.Length * 2];
        for (var i = 0; i < positions.Length; i++)
        {
            chars[i * 2] = (char)(positions[i] >> 8);
            chars[i * 2 + 1] = (char)(positions[i] & 0xFF);
        }

        return new string(chars);
    }

    private static long Instructions(string[] rows)
    {
        var width = rows[0].Length;
        var open = new bool[rows.Length * width];
        var robots = new List<int>();
        var shelters = new List<int>();
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < width; column++)
            {
                var cell = row * width + column;
                var tile = rows[row][column];
                open[cell] = tile != '#';
                if (tile == '@')
                {
                    robots.Add(cell);
                }
                else if (tile == 'S')
                {
                    shelters.Add(cell);
                }
            }
        }

        var costs = new int[robots.Count, shelters.Count];
        for (var robot = 0; robot < robots.Count; robot++)
        {
            var distance = Distances(open, width, robots[robot]);
            for (var shelter = 0; shelter < shelters.Count; shelter++)
            {
                costs[robot, shelter] = distance[shelters[shelter]];
            }
        }

        return Cheapest(costs);
    }

    private static int[] Distances(bool[] open, int width, int start)
    {
        var distance = new int[open.Length];
        Array.Fill(distance, -1);
        distance[start] = 0;
        var queue = new Queue<int>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var cell = queue.Dequeue();
            var row = cell / width;
            var column = cell % width;
            for (var direction = 0; direction < 4; direction++)
            {
                var nextRow = row + RowStep[direction];
                var nextColumn = column + ColumnStep[direction];
                if (nextRow < 0 || nextColumn < 0 || nextColumn >= width)
                {
                    continue;
                }

                var next = nextRow * width + nextColumn;
                if (next >= open.Length || !open[next] || distance[next] >= 0)
                {
                    continue;
                }

                distance[next] = distance[cell] + 1;
                queue.Enqueue(next);
            }
        }

        return distance;
    }

    // Robots never block each other for good, so the total is the cheapest way to hand out one shelter per robot.
    private static long Cheapest(int[,] costs)
    {
        var robots = costs.GetLength(0);
        var shelters = costs.GetLength(1);
        var best = new long[1 << shelters];
        Array.Fill(best, long.MaxValue);
        best[0] = 0;
        for (var mask = 0; mask < best.Length; mask++)
        {
            if (best[mask] == long.MaxValue)
            {
                continue;
            }

            var robot = BitOperations.PopCount((uint)mask);
            if (robot == robots)
            {
                continue;
            }

            for (var shelter = 0; shelter < shelters; shelter++)
            {
                if ((mask & (1 << shelter)) != 0 || costs[robot, shelter] < 0)
                {
                    continue;
                }

                var next = mask | (1 << shelter);
                var total = best[mask] + costs[robot, shelter];
                if (total < best[next])
                {
                    best[next] = total;
                }
            }
        }

        var answer = long.MaxValue;
        for (var mask = 0; mask < best.Length; mask++)
        {
            if (BitOperations.PopCount((uint)mask) == robots && best[mask] < answer)
            {
                answer = best[mask];
            }
        }

        return answer;
    }

    private static List<string[]> Regions(string input)
    {
        var regions = new List<string[]>();
        var current = new List<string>();
        foreach (var line in input.Split('\n'))
        {
            if (line.Trim().Length == 0)
            {
                if (current.Count > 0)
                {
                    regions.Add(current.ToArray());
                    current.Clear();
                }

                continue;
            }

            current.Add(line.TrimEnd());
        }

        if (current.Count > 0)
        {
            regions.Add(current.ToArray());
        }

        return regions;
    }
}
