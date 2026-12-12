using Xunit;

namespace AdventOfCode.Tests;

public class Day12Tests
{
    private const string Example = """
        Room "T":

        92tt9
        2929t
        TTt2T
        ttt29
        99t9t

        ##.##
        ##..#
        ..#..
        #...#
        ##.##

        Room "t":

        t9tt9
        9t2tt
        t9t9t
        tt22t
        9tt29

        ##.##
        ##..#
        ..#..
        #..##
        ##.##

        Room "9":

        92229
        ttt9t
        t2ttt
        t9t29
        9tt9t

        ##.##
        ###.#
        ..#..
        #.###
        ##.##

        Room "2":

        92299
        222t2
        222t2
        9t222
        29229

        ##.##
        #..##
        ..#..
        ##..#
        ##.##
        """;

    [Fact]
    public void Part1_walks_the_workshop_after_eight_expansions()
    {
        Assert.Equal("19472200", new Day12().Part1(Example));
    }

    [Fact]
    public void Steps_without_expansions_walks_the_room_template_once()
    {
        Assert.Equal(40, Day12.Steps(Example, 0));
    }

    [Fact]
    public void Part2_records_the_delivery()
    {
        Assert.Equal("delivered", new Day12().Part2(Example));
    }
}
