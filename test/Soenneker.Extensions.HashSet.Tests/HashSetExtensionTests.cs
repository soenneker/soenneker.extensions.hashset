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
}
