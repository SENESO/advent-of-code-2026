using Xunit;

namespace AdventOfCode.Tests;

public class Day08Tests
{
    private static string Example(long start, int length) => $"""
        Seed: abcde
        Password start: {start}
        Password length: {length}
        """;

    [Fact]
    public void Part1_reads_the_password_from_the_extended_seed()
    {
        Assert.Equal("dceacbed", new Day08().Part1(Example(60, 8)));
    }

    [Fact]
    public void Part1_reads_letters_the_first_steps_added()
    {
        Assert.Equal("abcdea", new Day08().Part1(Example(1, 6)));
        Assert.Equal("deacbedc", new Day08().Part1(Example(4, 8)));
    }

    [Fact]
    public void Part2_reads_the_password_a_hundred_trillion_letters_in()
    {
        Assert.Equal("edebcaac", new Day08().Part2(Example(60, 8)));
    }
}
