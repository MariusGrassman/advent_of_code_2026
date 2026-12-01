// Day 1: Dusty Shed
// Run with .NET 10: dotnet run Day01.cs -- input.txt
var path = args.Length > 0 ? args[0] : "input.txt";

// Count how often each ID appears.
var counts = File.ReadLines(path)
    .Where(line => !string.IsNullOrWhiteSpace(line))
    .Select(int.Parse)
    .GroupBy(id => id)
    .Select(group => (Id: group.Key, Count: group.Count()))
    .ToList();

Console.WriteLine($"Part 1: {ProductOfFirstThree(counts.OrderByDescending(x => x.Count))}");
Console.WriteLine($"Part 2: {ProductOfFirstThree(counts.OrderBy(x => x.Count))}");

// Multiply the IDs of the first three entries.
// Throws if 3rd and 4th place have the same count, since then there is no single answer.
static long ProductOfFirstThree(IEnumerable<(int Id, int Count)> ranked)
{
    var top = ranked.Take(4).ToList();
    if (top.Count > 3 && top[2].Count == top[3].Count)
        throw new InvalidOperationException(
            $"Tie for third place: {top[2].Id} and {top[3].Id} both appear {top[2].Count} times.");

    return top.Take(3).Aggregate(1L, (product, x) => product * x.Id);
}
