using Xunit;

namespace AdventOfCode.Tests;

public class Day01Tests
{
    private const string Example = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [Fact]
    public void Part1_multiplies_the_three_most_common_ids()
    {
        Assert.Equal("186276", new Day01().Part1(Example));
    }

    [Fact]
    public void Part2_multiplies_the_three_least_common_ids()
    {
        Assert.Equal("193050", new Day01().Part2(Example));
    }
}
