// Day 3: Foggy Forest
// Run with .NET 10: dotnet run Day03.cs -- input.txt
var path = args.Length > 0 ? args[0] : "input.txt";
var lines = File.ReadAllLines(path);

// Every tree as an (X, Y) position. X counts columns from the left, Y counts rows from the top.
var trees = new HashSet<(int X, int Y)>();
for (var y = 0; y < lines.Length; y++)
    for (var x = 0; x < lines[y].Length; x++)
        if (lines[y][x] == '#')
            trees.Add((x, y));

Console.WriteLine($"Part 1: {CountSquares(trees, allowRotated: false)}");
Console.WriteLine($"Part 2: {CountSquares(trees, allowRotated: true)}");

// Treat every pair of trees (a, b) as one edge of a square and look for the other two corners.
static int CountSquares(HashSet<(int X, int Y)> trees, bool allowRotated)
{
    var count = 0;
    foreach (var a in trees)
    {
        foreach (var b in trees)
        {
            // The step from a to b.
            var dx = b.X - a.X;
            var dy = b.Y - a.Y;

            // A square has four edges. Only the one that points right, and level or down, is used,
            // so every square is counted once and not four times.
            if (dx <= 0 || dy < 0)
                continue;

            // A grid-aligned square is one whose chosen edge is level.
            if (!allowRotated && dy != 0)
                continue;

            // The step (dx, dy) turned a quarter turn is (-dy, dx).
            // Taking that step from a and from b gives the other two corners.
            if (trees.Contains((a.X - dy, a.Y + dx)) && trees.Contains((b.X - dy, b.Y + dx)))
                count++;
        }
    }
    return count;
}
