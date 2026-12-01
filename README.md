# Advent of Code 2026

My C# solutions, one folder per day. Each folder has:

- `DayNN.cs`: the solution for both parts.
- `walkthrough.html`: how the solution works, step by step.
- `input.txt` and `example.txt`: puzzle inputs. They are git-ignored, so add your own.

## Running a day

The solutions are .NET 10 file-based apps, so there is no project file. From a day's folder:

```
dotnet run Day01.cs -- input.txt
```

The `nuget.config` in the repo root clears any private package feeds from your machine-wide NuGet settings. Without it, `dotnet run` can fail with `NU1301` (401 Unauthorized) on a machine that has company feeds configured.
