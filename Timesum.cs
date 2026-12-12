using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public sealed class TimeSumRow
{
    public TimeSumRow(string label, long count, BigInteger totalMilliseconds)
    {
        Label = label;
        Count = count;
        TotalMilliseconds = totalMilliseconds;
    }

    public string Label { get; }
    public long Count { get; }
    public BigInteger TotalMilliseconds { get; }
}

public static class TimeSum
{
    public static List<TimeSumRow> Aggregate(IEnumerable<string> lines)
    {
        var totals = new Dictionary<string, Accumulator>(StringComparer.Ordinal);

        foreach (var line in lines)
        {
            if (!TryParseLine(line, out var label, out var milliseconds))
            {
                continue;
            }

            if (!totals.TryGetValue(label, out var accumulator))
            {
                accumulator = new Accumulator();
                totals.Add(label, accumulator);
            }

            accumulator.Count++;
            accumulator.TotalMilliseconds += milliseconds;
        }

        var rows = new List<TimeSumRow>(totals.Count);
        foreach (var pair in totals)
        {
            rows.Add(new TimeSumRow(pair.Key, pair.Value.Count, pair.Value.TotalMilliseconds));
        }

        rows.Sort((left, right) =>
        {
            var totalComparison = right.TotalMilliseconds.CompareTo(left.TotalMilliseconds);
            return totalComparison != 0
                ? totalComparison
                : StringComparer.Ordinal.Compare(left.Label, right.Label);
        });

        return rows;
    }

    public static string Format(IEnumerable<TimeSumRow> rows)
    {
        var builder = new StringBuilder();
        var hasRows = false;

        foreach (var row in rows)
        {
            hasRows = true;
            builder.Append(row.Label)
                .Append(' ')
                .Append(row.Count)
                .Append(' ')
                .Append(row.TotalMilliseconds)
                .AppendLine();
        }

        return hasRows ? builder.ToString() : "timesum-cs: none" + Environment.NewLine;
    }

    private static bool TryParseLine(string line, out string label, out BigInteger milliseconds)
    {
        label = string.Empty;
        milliseconds = BigInteger.Zero;

        var tokens = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length != 2 || tokens[0].Length == 0 || !IsDigits(tokens[1]))
        {
            return false;
        }

        if (!BigInteger.TryParse(tokens[1], out milliseconds))
        {
            return false;
        }

        label = tokens[0];
        return true;
    }

    private static bool IsDigits(string value)
    {
        foreach (var character in value)
        {
            if (character < '0' || character > '9')
            {
                return false;
            }
        }

        return value.Length > 0;
    }

    private sealed class Accumulator
    {
        public long Count;
        public BigInteger TotalMilliseconds;
    }
}
