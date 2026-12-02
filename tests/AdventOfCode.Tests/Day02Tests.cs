using Xunit;

namespace AdventOfCode.Tests;

public class Day02Tests
{
    [Theory]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void Part1_sums_the_distance_to_each_next_waypoint(string program, string expected)
    {
        Assert.Equal(expected, new Day02().Part1(program));
    }

    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public void Part2_rearranges_the_program_to_travel_as_far_as_possible(string program, string expected)
    {
        Assert.Equal(expected, new Day02().Part2(program));
    }
}
