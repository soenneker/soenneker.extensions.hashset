using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Soenneker.Extensions.HashSet;

/// <summary>
/// A collection of useful HashSet extension methods
/// </summary>
public static class HashSetExtension
{
    /// <summary>
    /// Adds all items from <paramref name="items"/> into <paramref name="set"/>.
    /// Uses fast paths for common collection types and pre-grows capacity when the item count is known.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddRange<T>(this HashSet<T> set, IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(set);
        ArgumentNullException.ThrowIfNull(items);

        // Avoid "Collection was modified" if someone passes the same set instance.
        if (ReferenceEquals(set, items))
            return;

        if (items is T[] array)
        {
            AddSpan(set, array);
            return;
        }

        if (items is List<T> list)
        {
            AddSpan(set, CollectionsMarshal.AsSpan(list));
            return;
        }

        // Pre-grow if we can get a count without enumerating
        if (items is HashSet<T> other)
        {
            set.EnsureCapacity(Math.Max(set.Count, other.Count));
            foreach (T item in other)
                set.Add(item);

            return;
        }

        if (items.GetType() == typeof(Queue<T>))
        {
            var queue = (Queue<T>)items;
            AddCounted(set, queue.GetEnumerator(), queue.Count);
            return;
        }

        if (items.GetType() == typeof(Stack<T>))
        {
            var stack = (Stack<T>)items;
            AddCounted(set, stack.GetEnumerator(), stack.Count);
            return;
        }

        if (items.TryGetNonEnumeratedCount(out int addCount) && addCount > 0)
            set.EnsureCapacity(set.Count + addCount);

        foreach (T item in items)
            set.Add(item);
    }

    private static void AddCounted<T, TEnumerator>(HashSet<T> set, TEnumerator enumerator, int remaining)
        where TEnumerator : struct, IEnumerator<T>
    {
        try
        {
            if (remaining > set.Capacity - set.Count)
            {
                // Ignore an existing prefix before reserving room for new items.
                while (enumerator.MoveNext())
                {
                    if (set.Count == 0 || !set.Contains(enumerator.Current))
                    {
                        set.EnsureCapacity(set.Count + remaining);
                        set.Add(enumerator.Current);
                        break;
                    }

                    if (--remaining == 0)
                        return;
                }
            }

            while (enumerator.MoveNext())
                set.Add(enumerator.Current);
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    private static void AddSpan<T>(HashSet<T> set, ReadOnlySpan<T> items)
    {
        if (items.IsEmpty)
            return;

        // Delay growth while the batch only repeats entries already in the set.
        if (items.Length > 1 && items.Length > set.Capacity - set.Count)
        {
            if (set.Count != 0)
            {
                while (!items.IsEmpty && set.Contains(items[0]))
                    items = items[1..];
            }

            if (!items.IsEmpty)
                set.EnsureCapacity(set.Count + items.Length);
        }

        foreach (T item in items)
            set.Add(item);
    }
}
