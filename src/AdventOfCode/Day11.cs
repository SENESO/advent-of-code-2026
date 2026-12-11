namespace AdventOfCode;

/// <summary>Day 11: Sprawling Warehouse. Run the logistics software, then work out which location IDs reach pi.</summary>
public sealed class Day11 : ISolution
{
    private const long Item = 2026;

    public string Part1(string input)
    {
        var accumulator = Item;
        foreach (var step in Steps(input))
        {
            if (step.Runs(accumulator))
            {
                accumulator = step.Apply(accumulator);
            }
        }

        return accumulator.ToString();
    }

    // Every instruction is either a shift or a mirror of the accumulator, so the set of location IDs that end on
    // the item number can be built by walking the program backwards: undo the instruction, then keep only the
    // values that would have run it.
    public string Part2(string input)
    {
        var steps = Steps(input);
        var values = new List<Range> { new(Item, Item) };
        for (var index = steps.Count - 1; index >= 0; index--)
        {
            var step = steps[index];
            var reached = step.Flip ? Mirror(values, step.Value) : Shift(values, -step.Value);
            var inside = step.Condition == 0 ? reached : Clip(reached, step, keepsCondition: true);
            if (step.Condition != 0)
            {
                inside = Merge(inside, Clip(values, step, keepsCondition: false));
            }

            values = inside;
        }

        var count = 0L;
        foreach (var range in values)
        {
            count += range.High - range.Low + 1;
        }

        return count.ToString();
    }

    private static List<Step> Steps(string input)
    {
        var steps = new List<Step>();
        foreach (var line in input.Split('\n'))
        {
            var text = line.Trim();
            if (text.Length == 0)
            {
                continue;
            }

            var condition = 0;
            var bound = 0L;
            var guard = text.IndexOf(" if acc ", StringComparison.Ordinal);
            if (guard >= 0)
            {
                var clause = text[(guard + 8)..];
                condition = clause[0] == '<' ? -1 : 1;
                bound = long.Parse(clause[2..]);
                text = text[..guard];
            }

            const string Add = "acc = acc + ";
            if (text.StartsWith(Add, StringComparison.Ordinal))
            {
                steps.Add(new Step(false, long.Parse(text[Add.Length..]), condition, bound));
                continue;
            }

            const string Flip = "acc = ";
            var tail = text[Flip.Length..];
            steps.Add(new Step(true, long.Parse(tail[..tail.IndexOf(" - acc", StringComparison.Ordinal)]), condition, bound));
        }

        return steps;
    }

    private static List<Range> Shift(List<Range> values, long by)
    {
        var shifted = new List<Range>(values.Count);
        foreach (var range in values)
        {
            shifted.Add(new Range(range.Low + by, range.High + by));
        }

        return shifted;
    }

    private static List<Range> Mirror(List<Range> values, long around)
    {
        var mirrored = new List<Range>(values.Count);
        for (var index = values.Count - 1; index >= 0; index--)
        {
            mirrored.Add(new Range(around - values[index].High, around - values[index].Low));
        }

        return mirrored;
    }

    private static List<Range> Clip(List<Range> values, Step step, bool keepsCondition)
    {
        var clipped = new List<Range>(values.Count);
        foreach (var range in values)
        {
            var low = range.Low;
            var high = range.High;
            if (step.Condition < 0)
            {
                if (keepsCondition)
                {
                    high = Math.Min(high, step.Bound - 1);
                }
                else
                {
                    low = Math.Max(low, step.Bound);
                }
            }
            else if (keepsCondition)
            {
                low = Math.Max(low, step.Bound + 1);
            }
            else
            {
                high = Math.Min(high, step.Bound);
            }

            if (low <= high)
            {
                clipped.Add(new Range(low, high));
            }
        }

        return clipped;
    }

    private static List<Range> Merge(List<Range> first, List<Range> second)
    {
        var all = new List<Range>(first.Count + second.Count);
        all.AddRange(first);
        all.AddRange(second);
        all.Sort((left, right) => left.Low.CompareTo(right.Low));
        var merged = new List<Range>(all.Count);
        foreach (var range in all)
        {
            if (merged.Count > 0 && range.Low <= merged[^1].High + 1)
            {
                merged[^1] = new Range(merged[^1].Low, Math.Max(merged[^1].High, range.High));
                continue;
            }

            merged.Add(range);
        }

        return merged;
    }

    private readonly record struct Step(bool Flip, long Value, int Condition, long Bound)
    {
        public bool Runs(long accumulator) => Condition == 0
            || (Condition < 0 ? accumulator < Bound : accumulator > Bound);

        public long Apply(long accumulator) => Flip ? Value - accumulator : accumulator + Value;
    }

    private readonly record struct Range(long Low, long High);
}
