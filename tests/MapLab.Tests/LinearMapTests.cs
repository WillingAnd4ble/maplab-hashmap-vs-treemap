using MapLab;

namespace MapLab.Tests;

public class LinearMapTests
{
    // Example A: keys 7, 12, 3, 15.
    // 15 is the last key added, so a linear search must check all 4 entries to find it.
    // 99 was never added, so a linear search checks all 4 and then reports "missing".
    [Fact]
    public void ExampleA_FindsExistingKey_AndReportsMissingKey()
    {
        var map = new LinearMap<int, string>();
        map.Add(7, "seven");
        map.Add(12, "twelve");
        map.Add(3, "three");
        map.Add(15, "fifteen");

        Assert.Equal(4, map.Count);

        Assert.True(map.TryGetValue(15, out var found));
        Assert.Equal("fifteen", found);

        Assert.False(map.TryGetValue(99, out _));
    }
}
