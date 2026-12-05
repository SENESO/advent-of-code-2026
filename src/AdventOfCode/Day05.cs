namespace AdventOfCode;

/// <summary>Day 5: Rhythmic Factory. Distinct screen values reachable from 0 within a press limit.</summary>
public sealed class Day05 : ISolution
{
    public string Part1(string input) => Reachable(input, presses: 3, limit: int.MaxValue).Sum().ToString();

    public string Part2(string input) => Reachable(input, presses: int.MaxValue, limit: 9999).Sum().ToString();

    private static HashSet<int> Reachable(string input, int presses, int limit)
    {
        var buttons = Parse(input);
        var reached = new HashSet<int> { 0 };
        var frontier = new List<int> { 0 };
        for (var press = 0; press < presses && frontier.Count > 0; press++)
        {
            var next = new List<int>();
            foreach (var value in frontier)
            {
                foreach (var button in buttons)
                {
                    var result = button.Press(value);
                    if (result <= limit && reached.Add(result))
                    {
                        next.Add(result);
                    }
                }
            }

            frontier = next;
        }

        return reached;
    }

    private static List<Button> Parse(string input) =>
        input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(label => ToButton(label.Trim('[', ']')))
            .ToList();

    private static Button ToButton(string label) => label switch
    {
        "oct" => new Button(ButtonKind.Octal),
        "bksp" => new Button(ButtonKind.Backspace),
        ['*', .. var factor] => new Button(ButtonKind.Multiply, int.Parse(factor)),
        ['/', .. var divisor] => new Button(ButtonKind.Divide, int.Parse(divisor)),
        [var from, '-', '>', var to] => new Button(ButtonKind.Replace, From: from, To: to),
        _ => new Button(ButtonKind.Append, int.Parse(label)),
    };

    private enum ButtonKind
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace,
    }

    private readonly record struct Button(ButtonKind Kind, int Operand = 0, char From = '\0', char To = '\0')
    {
        public int Press(int value) => Kind switch
        {
            ButtonKind.Append => int.Parse(value.ToString() + Operand),
            ButtonKind.Multiply => value * Operand,
            ButtonKind.Divide => value / Operand,
            ButtonKind.Replace => int.Parse(value.ToString().Replace(From, To)),
            ButtonKind.Octal => int.Parse(Convert.ToString(value, 8)),
            _ => value / 10,
        };
    }
}
