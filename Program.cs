#nullable enable

using System;
using System.Collections.Generic;

// Q1. A generic class is declared with a type parameter such as T. The actual
// type is supplied when the class is used. Generics allow reusable code while
// preserving compile-time type safety and reducing duplicate implementations.
public class Box<T>
{
    public T Value { get; set; }

    public Box(T value)
    {
        Value = value;
    }
}

// Q2. Container<T> stores values of one chosen type. Add appends an item, and
// Get returns the item at a zero-based index. List<T> throws if the index is invalid.
public class Container<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public T Get(int index) => _items[index];
}

// Q3. Multiple type parameters let a generic type represent different types
// independently. Here, the key and value can have different types.
public class Pair<TKey, TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

// Q4. A generic method declares its own type parameter. ref is used so the
// caller's variables are swapped, rather than only local copies.
public static class GenericMethods
{
    public static void Swap<T>(ref T first, ref T second)
    {
        T temporary = first;
        first = second;
        second = temporary;
    }

    // Q5. IComparable<T> is required so values of T can be compared.
    public static T FindMax<T>(T first, T second)
        where T : IComparable<T>
    {
        return first.CompareTo(second) >= 0 ? first : second;
    }

    // Q10. This method demonstrates an interface constraint. It can call
    // CompareTo because every valid T must implement IComparable<T>.
    public static T GetLarger<T>(T first, T second)
        where T : IComparable<T>
    {
        return first.CompareTo(second) >= 0 ? first : second;
    }

    // Q13. default(T) returns the default value for T: for example, zero for
    // int and null for a reference type. The null-forgiving operator only
    // suppresses a nullable warning; it does not change the runtime value.
    public static T CreateDefault<T>() => default!;
}

// Q6. A generic interface defines a contract that can be implemented for
// different data types. The implementation provides the storage and behavior.
public interface IRepository<T>
{
    void Add(T item);
    T? GetById(int id);
    IReadOnlyList<T> GetAll();
    bool Remove(int id);
}

// Q7. The struct constraint requires T to be a non-nullable value type,
// such as int, DateTime, or a user-defined struct.
public class ValueHolder<T> where T : struct
{
    public T Value { get; }

    public ValueHolder(T value) => Value = value;
}

// Q8. The class constraint requires T to be a reference type. With nullable
// reference types enabled, class excludes nullable reference types; class?
// can be used when nullable reference types should also be accepted.
public class ReferenceHolder<T> where T : class
{
    public T Value { get; }

    public ReferenceHolder(T value) => Value = value;
}

// Q9. The new() constraint requires a public parameterless constructor and
// allows the generic class to create T with new T(). It must be listed last.
public class Factory<T> where T : new()
{
    public T Create() => new T();
}

public class Report
{
    public Report() { }
}

// Q11. A base class constraint requires T to derive from the specified base
// class and gives generic code access to the base class's members.
public class Animal
{
    public string Name { get; set; } = string.Empty;
}

public class AnimalShelter<T> where T : Animal
{
    public string GetAnimalName(T animal) => animal.Name;
}

// Q12. Multiple constraints are separated by commas. The base class comes
// first, interface constraints follow, and new() is last.
public class SortedStore<T>
    where T : Animal, IComparable<T>, new()
{
    public T Create() => new T();
}

// Q14. SafeList returns default(T) for an invalid index instead of throwing.
// That default is zero for int and null for a reference type.
public class SafeList<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public T? Get(int index)
    {
        if (index < 0 || index >= _items.Count)
            return default;

        return _items[index];
    }
}

// Q15. Covariance uses out T for a producer of T. Because IEnumerable<T>
// produces values, IEnumerable<string> can be used as IEnumerable<object>.
public static class VarianceExamples
{
    public static IEnumerable<object> CovarianceExample(IEnumerable<string> words)
    {
        return words;
    }

    // Q16. Contravariance uses in T for a consumer of T. An Action<object>
    // can be used as an Action<string>, because it can handle any string.
    public static Action<string> ContravarianceExample(Action<object> handler)
    {
        return handler;
    }
}

// Q17. Covariance (out T) applies to producers: a more specific type can be
// used where a more general type is expected. Contravariance (in T) applies
// to consumers and permits the reverse conversion. Both apply to reference types.

// Q18. Each closed generic type has its own static members. Counter<int> and
// Counter<string> therefore have separate Count fields.
public class Counter<T>
{
    public static int Count;
}

// Q19. A derived class can pass its own type parameter to the generic base,
// or specify a concrete type for the base class.
public class Repository<T>
{
    public T? Current { get; set; }
}

public class CachedRepository<T> : Repository<T>
{
    public bool IsCached { get; set; }
}

public class StringRepository : Repository<string>
{
}

// Q20. This generic cache supports optional expiration. Add replaces an
// existing key. Get throws if a key is missing or expired. Contains returns
// false for an expired item and removes it. A null lifetime means no expiration.
// This simple example is not thread-safe.
public class Cache<TKey, TValue> where TKey : notnull
{
    private sealed class Entry
    {
        public TValue Value { get; }
        public DateTimeOffset? ExpiresAt { get; }

        public Entry(TValue value, DateTimeOffset? expiresAt)
        {
            Value = value;
            ExpiresAt = expiresAt;
        }
    }

    private readonly Dictionary<TKey, Entry> _items = new();

    public void Add(TKey key, TValue value, TimeSpan? lifetime = null)
    {
        if (lifetime is { } duration && duration <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(lifetime), "Lifetime must be greater than zero.");
        }

        DateTimeOffset? expiresAt = lifetime is { } ttl
            ? DateTimeOffset.UtcNow.Add(ttl)
            : null;

        _items[key] = new Entry(value, expiresAt);
    }

    public TValue Get(TKey key)
    {
        if (!_items.TryGetValue(key, out Entry? entry))
            throw new KeyNotFoundException("The key was not found in the cache.");

        if (IsExpired(entry))
        {
            _items.Remove(key);
            throw new KeyNotFoundException("The cached item has expired.");
        }

        return entry.Value;
    }

    public bool Contains(TKey key)
    {
        if (!_items.TryGetValue(key, out Entry? entry))
            return false;

        if (!IsExpired(entry))
            return true;

        _items.Remove(key);
        return false;
    }

    public bool Remove(TKey key) => _items.Remove(key);

    private static bool IsExpired(Entry entry)
    {
        return entry.ExpiresAt is { } expiresAt
            && DateTimeOffset.UtcNow >= expiresAt;
    }
}
public static class Program
{
    public static void Main()
    {
        var box = new Box<string>("Generics work");
        Console.WriteLine(box.Value);

        var container = new Container<int>();
        container.Add(10);
        Console.WriteLine(container.Get(0));

        int first = 1;
        int second = 2;
        GenericMethods.Swap(ref first, ref second);
        Console.WriteLine($"After swap: {first}, {second}");

        var cache = new Cache<string, int>();
        cache.Add("answer", 42, TimeSpan.FromMinutes(5));
        Console.WriteLine($"Cached answer: {cache.Get("answer")}");
    }
}
