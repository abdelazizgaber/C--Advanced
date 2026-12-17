
using System;
using System.Collections.Generic;

// Q1: A generic class is a class that works with different data types.
// We use generics to reuse code and avoid writing many classes.

// Q2: Generic Container class
public class Container<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }
}

// Q3: Multiple type parameters
public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

// Q4 and Q5: Generic methods
public class GenericMethods
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    public static T FindMax<T>(T a, T b) where T : IComparable<T>
    {
        if (a.CompareTo(b) > 0)
            return a;

        return b;
    }

    // Q13: default returns the default value of a type.
    public static T GetDefault<T>()
    {
        return default(T);
    }
}

// Q6: Generic interface
public interface IRepository<T>
{
    void Add(T item);
    T GetById(int id);
    void Remove(int id);
}

// Q7: struct constraint means T must be a value type.
public class StructExample<T> where T : struct
{
    public T Value { get; set; }
}

// Q8: class constraint means T must be a reference type.
public class ClassExample<T> where T : class
{
    public T Value { get; set; }
}

// Q9: new() constraint means T must have a public empty constructor.
public class Factory<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}

// Q10: Interface constraint
public interface IPrintable
{
    void Print();
}

public class PrintableBox<T> where T : IPrintable
{
    public void Show(T item)
    {
        item.Print();
    }
}

// Q11: Base class constraint
public class Animal
{
}

public class AnimalBox<T> where T : Animal
{
    public T Item { get; set; }
}

// Q12: Multiple constraints
public class Dog : Animal, IPrintable, IDisposable
{
    public void Print()
    {
        Console.WriteLine("Dog");
    }

    public void Dispose()
    {
    }
}

public class PetManager<T>
    where T : Animal, IPrintable, IDisposable, new()
{
    public T Create()
    {
        return new T();
    }
}

// Q14: SafeList returns default if the index is invalid.
public class SafeList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        if (index < 0 || index >= items.Count)
            return default(T);

        return items[index];
    }
}

// Q15: Covariance uses out.
// It allows a more specific type to be used as a general type.
public interface IProducer<out T>
{
    T GetItem();
}

// Q16: Contravariance uses in.
// It allows a general type to be used as a more specific type.
public interface IConsumer<in T>
{
    void Consume(T item);
}

// Q17: Covariance uses out with return values.
// Contravariance uses in with method parameters.

// Q18: Each generic type has its own static members.
public class Counter<T>
{
    public static int Count = 0;

    public Counter()
    {
        Count++;
    }
}

// Q19: Inheriting from a generic class.
public class StringContainer : Container<string>
{
}

// Q20: Generic Cache with expiration support.
public class Cache<TKey, TValue> where TKey : notnull
{
    private Dictionary<TKey, TValue> items =
        new Dictionary<TKey, TValue>();

    private Dictionary<TKey, DateTime> expirationTimes =
        new Dictionary<TKey, DateTime>();

    public void Add(TKey key, TValue value, TimeSpan expiration)
    {
        items[key] = value;
        expirationTimes[key] = DateTime.Now.Add(expiration);
    }

    public TValue Get(TKey key)
    {
        if (Contains(key))
            return items[key];

        return default(TValue);
    }

    public bool Remove(TKey key)
    {
        expirationTimes.Remove(key);
        return items.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!items.ContainsKey(key))
            return false;

        if (DateTime.Now > expirationTimes[key])
        {
            Remove(key);
            return false;
        }

        return true;
    }
}
