using AdventOfCode;

if (args.Length != 1 || !int.TryParse(args[0], out var day) || day < 1 || day > 25)
{
    Console.Error.WriteLine("usage: dotnet run -- <day 1-25>");
    return 1;
}

var type = Type.GetType($"AdventOfCode.Day{day:D2}");
if (type is null)
{
    Console.Error.WriteLine($"day {day} is not solved yet");
    return 1;
}

var path = Path.Combine("inputs", $"day{day:D2}.txt");
if (!File.Exists(path))
{
    Console.Error.WriteLine($"missing {path}; puzzle inputs are personal and not committed (adventofcode.com asks us not to share them)");
    return 1;
}

var solution = (ISolution)Activator.CreateInstance(type)!;
var input = File.ReadAllText(path).TrimEnd();
Console.WriteLine($"part 1: {solution.Part1(input)}");
Console.WriteLine($"part 2: {solution.Part2(input)}");
return 0;
