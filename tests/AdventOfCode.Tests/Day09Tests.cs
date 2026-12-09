using Xunit;

namespace AdventOfCode.Tests;

public class Day09Tests
{
    private const string Example = """
        ...#..
        ......
        F...F.
        L..7..
        ......
        ...#..
        """;

    private const string ClosedLoop = """
        F-7
        |#|
        L-J
        """;

    private const string LongChain = """
        ..........
        .|.F..|...
        ..|....-..
        ...L.F-..J
        L...#...-.
        .....-...|
        ..7#L..|..
        |.........
        ..||..-.-.
        ..........
        """;

    [Fact]
    public void Part1_counts_the_traces_that_only_fit_one_shape()
    {
        Assert.Equal("290521", new Day09().Part1(Example));
    }

    [Fact]
    public void Part1_skips_the_damaged_traces_that_stay_ambiguous()
    {
        Assert.Equal("1853455", new Day09().Part1(LongChain));
    }

    [Fact]
    public void Part1_counts_a_board_that_is_already_complete()
    {
        Assert.Equal("50104", new Day09().Part1(ClosedLoop));
    }

    [Fact]
    public void Part2_completes_the_traces_into_a_single_loop()
    {
        Assert.Equal("662985", new Day09().Part2(Example));
    }

    [Fact]
    public void Part2_completes_a_long_chain_of_damaged_traces()
    {
        Assert.Equal("2663193", new Day09().Part2(LongChain));
    }

    [Fact]
    public void Part2_leaves_a_board_that_is_already_one_loop_alone()
    {
        Assert.Equal("50104", new Day09().Part2(ClosedLoop));
    }
}
