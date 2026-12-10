using Xunit;

namespace AdventOfCode.Tests;

public class Day10Tests
{
    private const string First = """
        ###################
        #@#...#@....#@....#
        #.#.#.#.###.#.#####
        #...#.#.#.#.#.#...#
        #.#####.#.#.#.#.#.#
        #....S#...#S#...#S#
        ###################
        """;

    private const string Second = """
        #########################
        #@..#.#@....#@..#.#@....#
        #.###.#.#####.#.#.#####.#
        #.....#.#...#.#.#.#.#...#
        #####.#.#.###.###.#.#.###
        #....S#....S#....S#....S#
        #########################
        """;

    private const string Third = """
        #########################
        #@..#...#@....#.#@......#
        #.#.#.#.#.#####.#.#.#####
        #.#...#.#.#.....#.#.....#
        #.#######.#.###.#.#####.#
        #...#...#.#...#.#.#...#.#
        #.#.#.###.###.#.#.###.#.#
        #.#....S#.....#S#...#..S#
        #########################
        """;

    [Fact]
    public void Part1_walks_one_robot_to_a_shelter()
    {
        Assert.Equal("28", new Day10().Part1(First));
    }

    [Fact]
    public void Part1_keeps_robots_out_of_the_same_shelter()
    {
        Assert.Equal("36", new Day10().Part1(Second));
    }

    [Fact]
    public void Part1_finds_the_cheapest_pairing_across_a_region()
    {
        Assert.Equal("48", new Day10().Part1(Third));
    }

    [Fact]
    public void Part2_broadcasts_one_instruction_to_the_whole_group()
    {
        Assert.Equal("21", new Day10().Part2(First));
        Assert.Equal("16", new Day10().Part2(Second));
        Assert.Equal("34", new Day10().Part2(Third));
    }

    [Fact]
    public void Part1_multiplies_the_regions_together()
    {
        Assert.Equal("48384", new Day10().Part1($"{First}\n\n{Second}\n\n{Third}"));
        Assert.Equal("11424", new Day10().Part2($"{First}\n\n{Second}\n\n{Third}"));
    }
}
