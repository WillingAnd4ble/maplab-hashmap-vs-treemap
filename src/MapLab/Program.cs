using MapLab;

// Example A: insert 7, 12, 3, 15 and look up 15.
var map = new LinearMap<int, string>();
map.Add(7, "seven");
map.Add(12, "twelve");
map.Add(3, "three");
map.Add(15, "fifteen");

Console.WriteLine($"Count = {map.Count}");
Console.WriteLine(map.TryGetValue(15, out var v15) ? $"15 -> {v15}" : "15 not found");
Console.WriteLine(map.TryGetValue(99, out var v99) ? $"99 -> {v99}" : "99 not found");
