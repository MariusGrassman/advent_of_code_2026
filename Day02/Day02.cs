// Day 2: Fulminating Farmland
// Run with .NET 10: dotnet run Day02.cs -- input.txt
const string Colours = "roygbv";

var path = args.Length > 0 ? args[0] : "input.txt";
var program = File.ReadAllText(path).Trim();

Console.WriteLine($"Part 1: {FollowProgram(program)}");
Console.WriteLine($"Part 2: {LongestRearrangement(program)}");

// Part 1: run the instructions in the order given.
static int FollowProgram(string program)
{
    var position = 0; // index into Colours; the robot starts on red
    var total = 0;
    foreach (var colour in program)
    {
        var target = ColourIndex(colour);
        total += Distance(position, target);
        position = target;
    }
    return total;
}

// Part 2: at every step use the remaining instruction that moves the robot furthest.
static int LongestRearrangement(string program)
{
    // remaining[i] = how many instructions of colour i are still unused.
    var remaining = new int[Colours.Length];
    foreach (var colour in program)
        remaining[ColourIndex(colour)]++;

    var position = 0;
    var total = 0;
    for (var step = 0; step < program.Length; step++)
    {
        // Try the longest move first and take the first colour that is still available.
        for (var distance = Colours.Length; distance >= 1; distance--)
        {
            var target = (position + distance) % Colours.Length;
            if (remaining[target] == 0)
                continue;

            remaining[target]--;
            total += distance;
            position = target;
            break;
        }
    }
    return total;
}

// Steps forward from one colour to the next waypoint of another: 1 to 6, never 0.
// The + 5 keeps the left side of % from going negative, since % in C# keeps the sign.
static int Distance(int from, int to) => (to - from + 5) % Colours.Length + 1;

static int ColourIndex(char colour)
{
    var index = Colours.IndexOf(colour);
    return index >= 0 ? index : throw new FormatException($"Unknown colour '{colour}'.");
}
