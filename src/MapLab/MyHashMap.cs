namespace MapLab;

/// <summary>
/// A hand-built hashmap using separate chaining.
/// An array of buckets; each bucket holds the (key, value) pairs whose hash lands there.
/// The hash function is passed in, so the experiment can swap a good hash for a terrible one.
/// </summary>
public sealed class MyHashMap<TKey, TValue> where TKey : notnull
{
    private List<(TKey Key, TValue Value)>[] _buckets;
    private readonly Func<TKey, int> _hash;
    private int _count = 0;
    
    public MyHashMap(int capacity = 16, Func<TKey, int>? hash = null)
    {
        _hash = hash ?? (k => EqualityComparer<TKey>.Default.GetHashCode(k));
        _buckets = new List<(TKey Key, TValue Value)>[capacity];
        for (int i = 0; i<capacity; i++)
        {
            _buckets[i] = new List<(TKey Key, TValue Value)>();
        }
    }

    public int Count => _count;

    /// <summary>Number of buckets. Doubles when the load factor (Count / Capacity) exceeds 0.75.</summary>
    public int Capacity => _buckets.Length;
    private int BucketIndex(TKey key) => _hash(key) % Capacity;
    /// <summary>Adds a new key. Throws ArgumentException if the key already exists (same rule as LinearMap).</summary>
    public void Add(TKey key, TValue value)
    {
        if (TryGetValue(key, out _)) throw new ArgumentException($"Key {key} already exists");

        _buckets[BucketIndex(key)].Add((key, value));
        _count++;
        if (_count > Capacity * 0.75) Resize();
    }
    /// <summary>Returns true and the value if the key exists, false otherwise.</summary>
    public bool TryGetValue(TKey key, out TValue value)
    {
        var bucket = _buckets[BucketIndex(key)];
        for(int i = 0; i < bucket.Count; i++)
        {
            if (EqualityComparer<TKey>.Default.Equals(bucket[i].Key, key))
            {
                value = bucket[i].Value;
                return true;
            }
        }
        value = default!;
        return false;
    }
    private void Resize()
    {
        var old = _buckets;
        _buckets = new List<(TKey Key, TValue Value)>[_buckets.Length*2];
        for (int i = 0; i < _buckets.Length ; i++)
        {
            _buckets[i] = new List<(TKey Key, TValue Value)>();
        }
        foreach (var bucket in old)
        {
            foreach (var pair in bucket)
            {
                _buckets[BucketIndex(pair.Key)].Add((pair.Key, pair.Value));
            }
        }
    }
}
