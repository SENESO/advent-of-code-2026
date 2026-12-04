using Xunit;

namespace AdventOfCode.Tests;

public class Day04Tests
{
    private const string Example = """
        rgbrgbrgbr
        ?rv
        o??v???y
        ??bg?v??
        ??b?????
        ???
        """;

    private const string Giant = """
        rro??
        ?g
        ?g???
        ??r?????
        ??g?
        ??
        yy?v?o
        ???v
        b?g??
        ?y??v?or
        ????r?o
        ??
        ?????
        ?r??v?r
        """;

    [Theory]
    [InlineData("rgbrgbrgbr", "3")]
    [InlineData("?rv", "2")]
    [InlineData("o??v???y", "5")]
    [InlineData("??bg?v??", "4")]
    [InlineData("??b?????", "1")]
    [InlineData("???", "1")]
    public void Part1_costs_the_shortest_instructions_per_barcode(string barcode, string expected)
    {
        Assert.Equal(expected, new Day04().Part1(barcode));
    }

    [Fact]
    public void Part1_sums_the_cost_of_every_barcode()
    {
        Assert.Equal("16", new Day04().Part1(Example));
    }

    [Fact]
    public void Part2_costs_the_shortest_instructions_for_the_joined_barcode()
    {
        Assert.Equal("16", new Day04().Part2(Giant));
    }

    [Fact]
    public void Part2_ignores_the_newlines_in_the_document()
    {
        const string Barcode = "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r";
        Assert.Equal("16", new Day04().Part2(Barcode));
    }
}
