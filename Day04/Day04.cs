// Day 4: Perilous Pier
// Run with .NET 10: dotnet run Day04.cs -- input.txt
var path = args.Length > 0 ? args[0] : "input.txt";
var barcodes = File.ReadLines(path)
    .Select(line => line.Trim())
    .Where(line => line.Length > 0)
    .ToList();

Console.WriteLine($"Part 1: {barcodes.Sum(ShortestInstructions)}");
Console.WriteLine($"Part 2: {ShortestInstructions(string.Concat(barcodes))}");

// The fewest instructions that repeat into the barcode. Lengths are tried from 1 upwards,
// so the first one that works is the shortest.
static int ShortestInstructions(string barcode)
{
    for (var length = 1; length < barcode.Length; length++)
        if (CanPrintWith(barcode, length))
            return length;

    // One instruction per colour always works.
    return barcode.Length;
}

// With this many instructions, instruction number (i % length) prints position i.
// The barcode can be printed if no instruction is asked for two different colours.
static bool CanPrintWith(string barcode, int length)
{
    var instructions = new char[length]; // '\0' means no colour chosen yet
    for (var i = 0; i < barcode.Length; i++)
    {
        var colour = barcode[i];
        if (colour == '?')
            continue;

        var slot = i % length;
        if (instructions[slot] == '\0')
            instructions[slot] = colour;
        else if (instructions[slot] != colour)
            return false;
    }
    return true;
}
