# timesum-cs

A saved timing log can repeat the same label while nobody has summed it. timesum-cs aggregates count and total milliseconds per label.

## What it does

timesum-cs reads a local text file one line at a time. A valid line has exactly two whitespace-separated tokens: a whitespace-free label followed by a non-negative integer number of milliseconds. Other lines are skipped. Output is one `<label> <count> <totalMs>` line per label, sorted by total milliseconds descending and then by label using ordinal comparison. It prints `timesum-cs: none` when no valid lines exist, returns 0 on success, and returns 2 for wrong arguments or an unopenable file.

## Quick start

```text
dotnet build timesum-cs.csproj -c Release
dotnet run --project timesum-cs.csproj -c Release -- sample.log
```

```text
deploy 1 325
test 2 300
build 2 175
```

The input is a saved local file; the program makes no network calls.

## Tests

```text
dotnet run --project tests/tests.csproj -c Release
```

.NET 8 base class library only, with no NuGet packages.

## Roadmap

Further work is tracked in [ROADMAP.md](ROADMAP.md), including average and maximum milliseconds columns.
