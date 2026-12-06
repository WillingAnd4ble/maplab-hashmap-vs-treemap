using System.Diagnostics.CodeAnalysis;

namespace MapLab;

/// <summary>
/// Phase 1: the "dumb" map. Stores pairs side by side and finds a key by
/// checking every entry one by one (linear search). This is the baseline
/// that the hashmap and the tree have to beat.
/// </summary>
/// <remarks>
public sealed class LinearMap<TKey, TValue> where TKey : notnull
{
    List<TKey> _key = new List<TKey>();
    List<TValue> _value = new List<TValue>();
    public int Count => _key.Count();
    public void Add(TKey key, TValue value)
    {
        if (TryGetValue(key, out _) == false)
        {
            _key.Add(key);
            _value.Add(value);
        } else throw new ArgumentException($"Key {key} already exists");
    }

    // Returns true and the value if the key exists, false otherwise.
    public bool TryGetValue(TKey key, out TValue value)
    {
        for (int i=0; i< _key.Count; i++)
        {
            // Use EqualityComparer<TKey>.Default, not _key[i].Equals(key):
            // the generic .Equals(object) boxes int keys (~24 B allocated per comparison),
            // which made linear search lose to Dictionary even at N = 1. See experiment_results.md.
            if (EqualityComparer<TKey>.Default.Equals(_key[i], key))
            {
                value = _value[i];
               return true;
            } 
        }
        value = default!;
        return false;
    }
}
