using Xunit;

namespace AdventOfCode.Tests;

public class Day11Tests
{
    private const string Example = """
        acc = acc + 48 if acc < 460
        acc = 1538 - acc
        acc = 2109 - acc if acc > 1055
        acc = acc + 513
        acc = acc + -8 if acc > 1554
        acc = 3937 - acc
        acc = 4773 - acc if acc > 2385
        acc = acc + 1 if acc > 2380
        acc = 4765 - acc if acc < 2382
        acc = acc + -1 if acc < 2384
        acc = 4769 - acc if acc < 2385
        acc = acc + -359
        """;

    [Fact]
    public void Part1_runs_the_software_on_item_2026()
    {
        Assert.Equal("3545", new Day11().Part1(Example));
    }

    [Fact]
    public void Part2_counts_the_location_ids_that_reach_the_item()
    {
        Assert.Equal("40", new Day11().Part2(Example));
    }
}
