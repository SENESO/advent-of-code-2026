using Xunit;

namespace AdventOfCode.Tests;

public class Day03Tests
{
    private static string Full(int size) => string.Join('\n', Enumerable.Repeat(new string('#', size), size));

    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", "1")]
    [InlineData(".#..#\n.....\n.....\n.#..#\n.....", "1")]
    [InlineData(".....\n.....\n.##..\n.##..\n.....", "1")]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", "1")]
    [InlineData("#..#\n.##.\n.##.\n#..#", "2")]
    [InlineData("#...#\n.....\n..#.#\n.....\n#.#.#", "2")]
    [InlineData("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", "2")]
    [InlineData(".##..\n.##.#\n.....\n#.##.\n..##.", "2")]
    [InlineData("#.#.#\n.....\n#.#.#\n.....\n#.#.#", "5")]
    public void Part1_counts_grid_aligned_squares(string map, string expected)
    {
        Assert.Equal(expected, new Day03().Part1(map));
    }

    [Fact]
    public void Part1_counts_every_square_in_a_full_grid()
    {
        Assert.Equal("30", new Day03().Part1(Full(5)));
    }

    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", "1")]
    [InlineData(".#...\n....#\n.....\n#....\n...#.", "1")]
    [InlineData("..#..\n.....\n#...#\n.....\n..#..", "1")]
    [InlineData("....#..\n.......\n#......\n.......\n......#\n.......\n..#....", "1")]
    [InlineData("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", "6")]
    [InlineData("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", "6")]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", "5")]
    public void Part2_counts_squares_at_any_rotation(string map, string expected)
    {
        Assert.Equal(expected, new Day03().Part2(map));
    }

    [Fact]
    public void Part2_counts_every_square_in_a_full_grid()
    {
        Assert.Equal("196", new Day03().Part2(Full(7)));
    }
}
