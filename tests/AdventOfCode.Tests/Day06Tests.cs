using Xunit;

namespace AdventOfCode.Tests;

public class Day06Tests
{
    private const string Example = """
        7-8
        6-9,8
        1-4,6
        5-7,6,2
        9-2,4
        3-1
        8-3
        """;

    [Fact]
    public void Part1_finds_the_light_in_the_middle_of_the_grid()
    {
        Assert.Equal("6", new Day06().Part1(Example));
    }

    [Fact]
    public void Place_lines_up_three_lights_and_reports_another()
    {
        Assert.Equal("12,22", new Day06().Place(Example, [(11, 20), (10, 22), (12, 20)], 7));
    }
}
