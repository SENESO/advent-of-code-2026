using Xunit;

namespace AdventOfCode.Tests;

public class Day07Tests
{
    private const string Example = """
        A is at 10606,13707
        B is +17,-161 from A
        C is -91,+60 from D
        E is at 10379,13888
        G is +0,-0 from H
        SHOVEL is between F and C
        F is at 9960,13817
        D is between E and B
        """;

    [Fact]
    public void Part1_finds_the_shovel_in_the_worked_example()
    {
        Assert.Equal("10185,13797", new Day07().Part1(Example));
    }

    [Fact]
    public void Part2_resolves_a_place_only_the_whole_system_pins_down()
    {
        Assert.Equal("9,1", new Day07().Part2("""
            A is at 0,0
            Z is between A and B
            B is +4,+0 from Z
            X is +1,+1 from B
            """));
    }
}
