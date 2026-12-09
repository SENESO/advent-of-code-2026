using System.Numerics;

namespace AdventOfCode;

/// <summary>Day 9: Peaceful Parlor. Deduce the damaged traces on the soft serve machine's mainboard.</summary>
public sealed class Day09 : ISolution
{
    public string Part1(string input)
    {
        var board = Board.Parse(input);
        board.Deduce();
        return board.DeducedPrintTime().ToString();
    }

    public string Part2(string input)
    {
        var board = Board.Parse(input);
        board.Deduce();
        board.Repair();
        return board.PrintTime().ToString();
    }

    private sealed class Board
    {
        private const int Up = 0;
        private const int Down = 1;
        private const int Left = 2;
        private const int Right = 3;

        private const string ShapeNames = "|-F7LJ";

        // The two directions each shape connects to, as bit masks over the four directions.
        private static readonly int[] Connections =
        {
            (1 << Up) | (1 << Down),
            (1 << Left) | (1 << Right),
            (1 << Down) | (1 << Right),
            (1 << Down) | (1 << Left),
            (1 << Up) | (1 << Right),
            (1 << Up) | (1 << Left),
        };

        private static readonly int[] Microseconds = { 2, 3, 5, 7, 11, 13 };
        private static readonly int[] Opposite = { Down, Up, Right, Left };
        private static readonly int[] RowStep = { -1, 1, 0, 0 };
        private static readonly int[] ColumnStep = { 0, 0, -1, 1 };

        // Per candidate set: the directions some shape connects to, and the directions some shape leaves free.
        private static readonly int[] Possible = new int[64];
        private static readonly int[] Avoidable = new int[64];

        static Board()
        {
            for (var mask = 0; mask < 64; mask++)
            {
                var possible = 0;
                var avoidable = 0;
                for (var shape = 0; shape < 6; shape++)
                {
                    if ((mask & (1 << shape)) == 0)
                    {
                        continue;
                    }

                    possible |= Connections[shape];
                    avoidable |= 0b1111 & ~Connections[shape];
                }

                Possible[mask] = possible;
                Avoidable[mask] = avoidable;
            }
        }

        private readonly int _width;
        private readonly int[] _candidates;
        private readonly int[] _neighbours;
        private readonly int[] _outlets;
        private readonly int[] _traces;
        private readonly int[] _pocketOf;
        private readonly List<int[]> _pockets = new();
        private readonly List<int[][]> _pocketConfigs = new();

        private Board(string[] rows)
        {
            _width = rows[0].Length;
            var cells = rows.Length * _width;
            _candidates = new int[cells];
            _neighbours = new int[cells * 4];
            _outlets = new int[cells];
            _pocketOf = new int[cells];
            Array.Fill(_neighbours, -1);
            Array.Fill(_pocketOf, -1);

            var traces = new List<int>(cells);
            for (var row = 0; row < rows.Length; row++)
            {
                for (var column = 0; column < _width; column++)
                {
                    var cell = row * _width + column;
                    var tile = rows[row][column];
                    _candidates[cell] = tile switch
                    {
                        '#' => 0,
                        '.' => 0b111111,
                        _ => 1 << ShapeNames.IndexOf(tile),
                    };

                    if (_candidates[cell] != 0)
                    {
                        traces.Add(cell);
                    }
                }
            }

            _traces = traces.ToArray();
            foreach (var cell in _traces)
            {
                var row = cell / _width;
                var column = cell % _width;
                for (var direction = 0; direction < 4; direction++)
                {
                    var nextRow = row + RowStep[direction];
                    var nextColumn = column + ColumnStep[direction];
                    if (nextRow < 0 || nextRow >= rows.Length || nextColumn < 0 || nextColumn >= _width)
                    {
                        continue;
                    }

                    var next = nextRow * _width + nextColumn;
                    if (_candidates[next] == 0)
                    {
                        continue;
                    }

                    _neighbours[cell * 4 + direction] = next;
                    _outlets[cell] |= 1 << direction;
                }
            }
        }

        public static Board Parse(string input)
        {
            var rows = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return new Board(rows);
        }

        // A trace connects to its neighbour exactly when the neighbour connects back, so a shape can be dropped as
        // soon as one of its sides disagrees with what the neighbour still allows. Every drop can free up a
        // neighbour, so the drops run to a fixed point.
        public void Deduce()
        {
            var queue = new Queue<int>(_traces);
            var queued = new bool[_candidates.Length];
            foreach (var cell in _traces)
            {
                queued[cell] = true;
            }

            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();
                queued[cell] = false;
                var keep = Filter(cell);
                if (keep == _candidates[cell])
                {
                    continue;
                }

                _candidates[cell] = keep;
                for (var direction = 0; direction < 4; direction++)
                {
                    var next = _neighbours[cell * 4 + direction];
                    if (next >= 0 && !queued[next])
                    {
                        queued[next] = true;
                        queue.Enqueue(next);
                    }
                }
            }
        }

        public long DeducedPrintTime()
        {
            long total = 0;
            foreach (var cell in _traces)
            {
                if (IsSingle(_candidates[cell]))
                {
                    total += PrintTime(cell, BitOperations.TrailingZeroCount(_candidates[cell]));
                }
            }

            return total;
        }

        public long PrintTime()
        {
            long total = 0;
            foreach (var cell in _traces)
            {
                total += PrintTime(cell, BitOperations.TrailingZeroCount(_candidates[cell]));
            }

            return total;
        }

        // The traces still open sit in small pockets, and each pocket can be run through a few ways without the loop
        // closing on itself. Two pockets are joined wherever the fixed traces lead from one to the other, so a way
        // through a pocket that joins two traces already joined up elsewhere would leave a loop of its own behind.
        // Ruling those out and repeating settles almost every pocket, and a search over what is left finishes it.
        public void Repair()
        {
            ResolvePockets();
            if (_pockets.Count == 0)
            {
                Verify();
                return;
            }

            var codes = new List<int>();
            var pocketCodes = new int[_pockets.Count][];
            for (var index = 0; index < _pockets.Count; index++)
            {
                var ports = new List<int>();
                foreach (var cell in _pockets[index])
                {
                    for (var direction = 0; direction < 4; direction++)
                    {
                        var next = _neighbours[cell * 4 + direction];
                        if (next < 0 || _pocketOf[next] == index || !IsSingle(_candidates[next]))
                        {
                            continue;
                        }

                        if ((Connections[BitOperations.TrailingZeroCount(_candidates[next])] & (1 << Opposite[direction])) == 0)
                        {
                            continue;
                        }

                        ports.Add(cell * 4 + direction);
                        codes.Add(cell * 4 + direction);
                    }
                }

                pocketCodes[index] = ports.ToArray();
            }

            var indexOf = new Dictionary<int, int>();
            for (var i = 0; i < codes.Count; i++)
            {
                indexOf[codes[i]] = i;
            }

            var outside = new int[codes.Count];
            for (var i = 0; i < codes.Count; i++)
            {
                var partner = Follow(codes[i]);
                outside[i] = partner < 0 ? -1 : indexOf.TryGetValue(partner, out var other) ? other : -1;
                if (outside[i] < 0)
                {
                    throw new InvalidOperationException("the traces cannot be joined into a single loop");
                }
            }

            var options = new int[]?[_pockets.Count][];
            for (var index = 0; index < _pockets.Count; index++)
            {
                var pairings = new int[]?[_pocketConfigs[index].Length];
                for (var k = 0; k < pairings.Length; k++)
                {
                    pairings[k] = PairInside(index, _pocketConfigs[index][k], pocketCodes[index], indexOf);
                }

                options[index] = pairings;
            }

            var chosen = new int[_pockets.Count];
            Array.Fill(chosen, -1);
            if (!Search(codes.Count, outside, options, pocketCodes, indexOf, chosen))
            {
                throw new InvalidOperationException("the traces cannot be joined into a single loop");
            }

            for (var index = 0; index < _pockets.Count; index++)
            {
                foreach (var cell in _pockets[index])
                {
                    _candidates[cell] = 1 << _pocketConfigs[index][chosen[index]][cell];
                }
            }

            Verify();
        }

        // The loop runs through every port once, so it can be walked: cross a port, follow the fixed traces to the
        // next one, and repeat. A pocket is settled the first time the walk reaches it. Coming back to a port that
        // has already been used would leave a second loop behind, so that way is dropped where it happens.
        private bool Search(int ports, int[] outside, int[]?[][] options, int[][] pocketCodes, Dictionary<int, int> indexOf, int[] chosen)
        {
            var owner = new int[ports];
            var slot = new int[ports];
            Array.Fill(owner, -1);
            for (var pocket = 0; pocket < _pockets.Count; pocket++)
            {
                for (var k = 0; k < pocketCodes[pocket].Length; k++)
                {
                    var port = indexOf[pocketCodes[pocket][k]];
                    owner[port] = pocket;
                    slot[port] = k;
                }
            }

            var visited = new bool[ports];
            visited[0] = true;
            return new Walk(ports, outside, options, pocketCodes, owner, slot, chosen, visited).Step(0, 1);
        }

        private sealed class Walk
        {
            private readonly int[] _outside;
            private readonly int[]?[][] _options;
            private readonly int[][] _codes;
            private readonly int[] _owner;
            private readonly int[] _slot;
            private readonly int[] _chosen;
            private readonly bool[] _visited;
            private readonly int[] _mark;
            private readonly int[] _queue;
            private readonly int _ports;
            private int _round;

            public Walk(int ports, int[] outside, int[]?[][] options, int[][] codes, int[] owner, int[] slot, int[] chosen, bool[] visited)
            {
                _ports = ports;
                _outside = outside;
                _options = options;
                _codes = codes;
                _owner = owner;
                _slot = slot;
                _chosen = chosen;
                _visited = visited;
                _mark = new int[ports];
                _queue = new int[ports];
            }

            public bool Step(int port, int used)
            {
                if (!Reachable(port, used))
                {
                    return false;
                }

                var pocket = _owner[port];
                var taken = _chosen[pocket];
                if (taken >= 0)
                {
                    var pairing = _options[pocket][taken];
                    if (pairing is null)
                    {
                        return false;
                    }

                    var partner = pairing[_slot[port]];
                    return !_visited[partner] && Cross(partner, used);
                }

                var ways = _options[pocket].Length;
                for (var k = 0; k < ways; k++)
                {
                    var pairing = _options[pocket][k];
                    if (pairing is null)
                    {
                        continue;
                    }

                    var partner = pairing[_slot[port]];
                    if (_visited[partner])
                    {
                        continue;
                    }

                    _chosen[pocket] = k;
                    if (Cross(partner, used))
                    {
                        return true;
                    }

                    _chosen[pocket] = -1;
                }

                return false;
            }

            // Whatever is left of the loop has to hang together: from where the walk stands, every port it has not
            // used yet must be reachable through the traces still open. A choice that cuts a piece of the loop off
            // is dropped here instead of hundreds of steps later.
            private bool Reachable(int from, int used)
            {
                var round = ++_round;
                _mark[from] = round;
                _queue[0] = from;
                var tail = 1;
                var seen = 0;
                for (var head = 0; head < tail; head++)
                {
                    var port = _queue[head];
                    var next = _outside[port];
                    if (!_visited[next] && _mark[next] != round)
                    {
                        _mark[next] = round;
                        _queue[tail++] = next;
                        seen++;
                    }

                    var pocket = _owner[port];
                    var taken = _chosen[pocket];
                    var ways = taken >= 0 ? taken + 1 : _options[pocket].Length;
                    for (var k = taken >= 0 ? taken : 0; k < ways; k++)
                    {
                        var pairing = _options[pocket][k];
                        if (pairing is null)
                        {
                            continue;
                        }

                        var partner = pairing[_slot[port]];
                        if (!_visited[partner] && _mark[partner] != round)
                        {
                            _mark[partner] = round;
                            _queue[tail++] = partner;
                            seen++;
                        }
                    }
                }

                return seen == _ports - used;
            }

            private bool Cross(int port, int used)
            {
                var next = _outside[port];
                if (next < 0)
                {
                    return false;
                }

                _visited[port] = true;
                if (next == 0)
                {
                    if (used + 1 == _ports)
                    {
                        return true;
                    }
                }
                else if (!_visited[next])
                {
                    _visited[next] = true;
                    if (Step(next, used + 2))
                    {
                        return true;
                    }

                    _visited[next] = false;
                }

                _visited[port] = false;
                return false;
            }
        }

        private static bool Closes(int[] parent, int[] codes, Dictionary<int, int> indexOf, int[] pairing)
        {
            for (var k = 0; k < codes.Length; k++)
            {
                if (Find(parent, indexOf[codes[k]]) == Find(parent, pairing[k]))
                {
                    return true;
                }
            }

            return false;
        }

        private int Follow(int code)
        {
            var cell = code / 4;
            var direction = code % 4;
            var next = _neighbours[cell * 4 + direction];
            var entered = Opposite[direction];
            while (true)
            {
                if (next < 0 || !IsSingle(_candidates[next]))
                {
                    return -1;
                }

                var connections = Connections[BitOperations.TrailingZeroCount(_candidates[next])];
                if ((connections & (1 << entered)) == 0)
                {
                    return -1;
                }

                var exit = BitOperations.TrailingZeroCount(connections & ~(1 << entered));
                var after = _neighbours[next * 4 + exit];
                if (after < 0)
                {
                    return -1;
                }

                if (_pocketOf[after] >= 0)
                {
                    return after * 4 + Opposite[exit];
                }

                next = after;
                entered = Opposite[exit];
            }
        }

        private int[]? PairInside(int pocket, int[] config, int[] codes, Dictionary<int, int> indexOf)
        {
            foreach (var cell in _pockets[pocket])
            {
                var connections = Connections[config[cell]];
                for (var direction = 0; direction < 4; direction++)
                {
                    if ((connections & (1 << direction)) == 0)
                    {
                        continue;
                    }

                    var next = _neighbours[cell * 4 + direction];
                    if (next >= 0 && _pocketOf[next] == pocket)
                    {
                        continue;
                    }

                    if (!indexOf.ContainsKey(cell * 4 + direction))
                    {
                        return null;
                    }
                }
            }

            var pairing = new int[codes.Length];
            for (var i = 0; i < codes.Length; i++)
            {
                var cell = codes[i] / 4;
                var direction = codes[i] % 4;
                var connections = Connections[config[cell]];
                var exit = BitOperations.TrailingZeroCount(connections & ~(1 << direction));
                var next = _neighbours[cell * 4 + exit];
                var entered = Opposite[exit];
                var partner = -1;
                while (partner < 0)
                {
                    if (next < 0 || config[next] < 0)
                    {
                        return null;
                    }

                    var inside = Connections[config[next]];
                    if ((inside & (1 << entered)) == 0)
                    {
                        return null;
                    }

                    var out2 = BitOperations.TrailingZeroCount(inside & ~(1 << entered));
                    var after = _neighbours[next * 4 + out2];
                    if (after < 0)
                    {
                        return null;
                    }

                    if (_pocketOf[after] == pocket)
                    {
                        next = after;
                        entered = Opposite[out2];
                        continue;
                    }

                    if (!indexOf.TryGetValue(next * 4 + out2, out partner))
                    {
                        return null;
                    }
                }

                pairing[i] = partner;
            }

            return pairing;
        }

        private void Verify()
        {
            foreach (var trace in _traces)
            {
                if (!IsSingle(_candidates[trace]))
                {
                    throw new InvalidOperationException("the traces cannot be joined into a single loop");
                }
            }

            var visited = new bool[_candidates.Length];
            var start = _traces[0];
            var cell = start;
            var entered = -1;
            var count = 0;
            while (true)
            {
                if (visited[cell])
                {
                    throw new InvalidOperationException("the traces cannot be joined into a single loop");
                }

                visited[cell] = true;
                count++;
                var connections = Connections[BitOperations.TrailingZeroCount(_candidates[cell])];
                var exit = entered < 0
                    ? BitOperations.TrailingZeroCount(connections)
                    : BitOperations.TrailingZeroCount(connections & ~(1 << entered));
                var next = _neighbours[cell * 4 + exit];
                if (next < 0)
                {
                    throw new InvalidOperationException("the traces cannot be joined into a single loop");
                }

                if (next == start)
                {
                    break;
                }

                cell = next;
                entered = Opposite[exit];
            }

            if (count != _traces.Length)
            {
                throw new InvalidOperationException("the traces cannot be joined into a single loop");
            }
        }

        private void ResolvePockets()
        {
            var seen = new bool[_candidates.Length];
            var pocket = new List<int>();
            foreach (var cell in _traces)
            {
                if (seen[cell] || IsSingle(_candidates[cell]))
                {
                    continue;
                }

                pocket.Clear();
                var pending = new Stack<int>();
                pending.Push(cell);
                seen[cell] = true;
                while (pending.Count > 0)
                {
                    var current = pending.Pop();
                    pocket.Add(current);
                    for (var direction = 0; direction < 4; direction++)
                    {
                        var next = _neighbours[current * 4 + direction];
                        if (next >= 0 && !seen[next] && !IsSingle(_candidates[next]))
                        {
                            seen[next] = true;
                            pending.Push(next);
                        }
                    }
                }

                var cells = pocket.ToArray();
                var shapes = new int[_candidates.Length];
                Array.Fill(shapes, -1);
                var found = new List<int[]>();
                var original = (int[])_candidates.Clone();
                Gather(cells, shapes, found);
                Array.Copy(original, _candidates, _candidates.Length);
                if (found.Count == 1)
                {
                    foreach (var settled in cells)
                    {
                        _candidates[settled] = 1 << found[0][settled];
                    }
                }
                else if (found.Count > 1)
                {
                    var index = _pockets.Count;
                    foreach (var settled in cells)
                    {
                        _pocketOf[settled] = index;
                    }

                    _pockets.Add(cells);
                    _pocketConfigs.Add(found.ToArray());
                }
            }
        }

        private void Gather(int[] pocket, int[] shapes, List<int[]> found)
        {
            var next = -1;
            var fewest = 99;
            foreach (var cell in pocket)
            {
                if (shapes[cell] >= 0)
                {
                    continue;
                }

                var options = BitOperations.PopCount((uint)_candidates[cell]);
                if (options < fewest)
                {
                    fewest = options;
                    next = cell;
                }
            }

            if (next < 0)
            {
                if (!ClosesOnItself(pocket))
                {
                    found.Add((int[])shapes.Clone());
                }

                return;
            }

            var mask = _candidates[next];
            for (var shape = 0; shape < 6; shape++)
            {
                if ((mask & (1 << shape)) == 0)
                {
                    continue;
                }

                var saved = (int[])_candidates.Clone();
                shapes[next] = shape;
                _candidates[next] = 1 << shape;
                if (Settle(pocket))
                {
                    Gather(pocket, shapes, found);
                }

                Array.Copy(saved, _candidates, _candidates.Length);
                shapes[next] = -1;
            }
        }

        private bool Settle(int[] pocket)
        {
            var changed = true;
            while (changed)
            {
                changed = false;
                foreach (var cell in pocket)
                {
                    var keep = Filter(cell);
                    if (keep == 0)
                    {
                        return false;
                    }

                    if (keep != _candidates[cell])
                    {
                        _candidates[cell] = keep;
                        changed = true;
                    }
                }
            }

            return true;
        }

        private bool ClosesOnItself(int[] pocket)
        {
            var parent = new Dictionary<int, int>();
            foreach (var cell in pocket)
            {
                parent[cell] = cell;
            }

            foreach (var cell in pocket)
            {
                var connections = Connections[BitOperations.TrailingZeroCount(_candidates[cell])];
                for (var direction = 0; direction < 4; direction++)
                {
                    if ((connections & (1 << direction)) == 0)
                    {
                        continue;
                    }

                    var next = _neighbours[cell * 4 + direction];
                    if (next <= cell || !parent.ContainsKey(next))
                    {
                        continue;
                    }

                    if (Find(parent, cell) == Find(parent, next))
                    {
                        return true;
                    }

                    parent[Find(parent, cell)] = Find(parent, next);
                }
            }

            return false;
        }

        private static int Find(Dictionary<int, int> parent, int cell)
        {
            while (parent[cell] != cell)
            {
                cell = parent[cell] = parent[parent[cell]];
            }

            return cell;
        }

        private static int Find(int[] parent, int port)
        {
            while (parent[port] != port)
            {
                port = parent[port] = parent[parent[port]];
            }

            return port;
        }

        private static void Union(int[] parent, int first, int second)
        {
            var a = Find(parent, first);
            var b = Find(parent, second);
            if (a != b)
            {
                parent[a] = b;
            }
        }

        private int Filter(int cell)
        {
            var keep = 0;
            for (var shape = 0; shape < 6; shape++)
            {
                if ((_candidates[cell] & (1 << shape)) == 0)
                {
                    continue;
                }

                var connections = Connections[shape];
                if ((connections & ~_outlets[cell]) != 0)
                {
                    continue;
                }

                var fits = true;
                for (var direction = 0; direction < 4 && fits; direction++)
                {
                    var next = _neighbours[cell * 4 + direction];
                    if (next < 0)
                    {
                        continue;
                    }

                    var wanted = 1 << Opposite[direction];
                    fits = (connections & (1 << direction)) != 0
                        ? (Possible[_candidates[next]] & wanted) != 0
                        : (Avoidable[_candidates[next]] & wanted) != 0;
                }

                if (fits)
                {
                    keep |= 1 << shape;
                }
            }

            return keep;
        }

        private long PrintTime(int cell, int shape) =>
            (long)Microseconds[shape] * (1 + cell / _width + 1000 * (cell % _width));

        private static bool IsSingle(int mask) => mask != 0 && (mask & (mask - 1)) == 0;
    }
}
