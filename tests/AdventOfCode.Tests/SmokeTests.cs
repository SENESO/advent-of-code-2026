using Xunit;

namespace AdventOfCode.Tests;

public class SmokeTests
{
    [Fact]
    public void The_harness_is_wired_up()
    {
        Assert.True(typeof(ISolution).IsInterface);
    }
}
