using Xunit;

namespace AdventOfCode.Tests;

public class Day05Tests
{
    private const string Example = "[9] [*9] [/2] [1->9] [oct] [bksp]";

    [Theory]
    [InlineData("[3]", "369")]
    [InlineData("[9] [/7]", "1141")]
    [InlineData("[9] [*9]", "3627")]
    [InlineData("[0->8]", "8")]
    [InlineData("[bksp]", "0")]
    [InlineData("[oct]", "0")]
    public void Part1_sums_the_values_reachable_in_three_presses(string buttons, string expected)
    {
        Assert.Equal(expected, new Day05().Part1(buttons));
    }

    [Fact]
    public void Part1_sums_every_distinct_value()
    {
        Assert.Equal("4268", new Day05().Part1(Example));
    }

    [Fact]
    public void Part2_stops_at_four_digits()
    {
        Assert.Equal("11106", new Day05().Part2("[9]"));
    }

    [Fact]
    public void Part2_sums_every_distinct_value()
    {
        Assert.Equal("35332647", new Day05().Part2(Example));
    }
}
