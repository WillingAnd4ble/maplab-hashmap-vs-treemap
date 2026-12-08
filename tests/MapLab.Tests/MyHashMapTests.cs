using MapLab;

namespace MapLab.Tests;

public class MyHashMapTests
{
    // Trace A again: 4 buckets, int keys. The default hash of an int is the int itself,
    // so bucket = key % 4:  0:[12]  1:[]  2:[]  3:[7, 3, 15].
    // 15 shares bucket 3 with 7 and 3, so finding it means walking that chain.
    [Fact]
    public void ExampleA_FindsExistingKey_AndReportsMissingKey()
    {
        var map = new MyHashMap<int, string>(capacity: 4);
        map.Add(7, "seven");
        map.Add(12, "twelve");
        map.Add(3, "three");
        map.Add(15, "fifteen");

        Assert.Equal(4, map.Count);
        Assert.True(map.TryGetValue(15, out var found));
        Assert.Equal("fifteen", found);
        Assert.False(map.TryGetValue(99, out _));
    }

    // Terrible hash: every key goes to the same bucket, so the map is one long chain.
    // It must still give CORRECT answers. A bad hash makes a map slow, never wrong.
    [Fact]
    public void TerribleHash_IsSlowButStillCorrect()
    {
        var map = new MyHashMap<int, string>(capacity: 4, hash: _ => 0);
        map.Add(7, "seven");
        map.Add(12, "twelve");
        map.Add(3, "three");
        map.Add(15, "fifteen");

        Assert.Equal(4, map.Count);
        Assert.True(map.TryGetValue(15, out var found));
        Assert.Equal("fifteen", found);
        Assert.False(map.TryGetValue(99, out _));
    }

    // Start with 4 buckets and add 100 keys. Without resizing, the load factor would be 100 / 4 = 25,
    // so chains of ~25 keys each. The map must grow (Capacity > 4) and still find every key afterwards.
    [Fact]
    public void Grows_WhenItGetsFull_AndKeepsAllKeys()
    {
        var map = new MyHashMap<int, int>(capacity: 4);
        for (int k = 0; k < 100; k++) map.Add(k, k * 10);

        Assert.Equal(100, map.Count);
        Assert.True(map.Capacity > 4);
        for (int k = 0; k < 100; k++)
        {
            Assert.True(map.TryGetValue(k, out int v));
            Assert.Equal(k * 10, v);
        }
    }
}
