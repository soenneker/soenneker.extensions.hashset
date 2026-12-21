using System.Collections.Generic;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.HashSet.Tests;

public class HashSetExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task Repeated_batches_only_grow_the_set_when_needed()
    {
        var set = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase) { "a", "b", "c" };
        int capacity = set.Capacity;
        set.AddRange(new List<string> { "A", "B", "c" });
        await Assert.That(set.Capacity).IsEqualTo(capacity);
        set.AddRange(new[] { "a", "D", "d", "e" });
        await Assert.That(set.SetEquals(new[] { "a", "b", "c", "d", "e" })).IsTrue();
    }

    [Test]
    public async System.Threading.Tasks.Task AddingOneDuplicateDoesNotGrowFullSet()
    {
        var set = new HashSet<int>(3) { 1, 2, 3 };
        int capacity = set.Capacity;
        set.AddRange(new[] { 2 });
        set.AddRange(new List<int> { 3 });
        await Assert.That(set.Capacity).IsEqualTo(capacity);
        set.AddRange(new[] { 4 });
        await Assert.That(set.Count).IsEqualTo(4);
    }

    [Test]
    public void Queue_and_stack_respect_the_comparer_and_skip_existing_prefixes()
    {
        var set = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase) { "a", "b", "c" };
        int capacity = set.Capacity;
        set.AddRange(new Queue<string>(new[] { "A", "b", "C" }));
        if (capacity != set.Capacity)
            throw new System.InvalidOperationException("Duplicate batch increased capacity.");

        set.AddRange(new Stack<string>(new[] { "e", "d", "C", "B" }));
        if (!set.SetEquals(new[] { "a", "b", "c", "d", "e" }))
            throw new System.InvalidOperationException("Partial batch lost items.");
    }
}
