using System;
using System.Collections.Generic;
using System.Numerics;

public static class Test
{
    public static void Main()
    {
        Grouping();
        SortOrderAndTieBreak();
        SkipsMalformedLines();
        EmptyInputIsNone();
        Console.WriteLine("timesum-cs tests passed");
    }

    private static void Grouping()
    {
        var rows = TimeSum.Aggregate(new[] { "build 10", "build 25", "test 5" });
        Assert(rows.Count == 2, "group count");
        Assert(rows[0].Label == "build", "group label");
        Assert(rows[0].Count == 2, "group line count");
        Assert(rows[0].TotalMilliseconds == new BigInteger(35), "group total");
    }

    private static void SortOrderAndTieBreak()
    {
        var rows = TimeSum.Aggregate(new[] { "zeta 10", "alpha 5", "alpha 5", "middle 10" });
        Assert(rows[0].Label == "alpha", "largest total first");
        Assert(rows[1].Label == "middle", "ordinal tie after largest");
        Assert(rows[2].Label == "zeta", "ordinal tie last");
    }

    private static void SkipsMalformedLines()
    {
        var rows = TimeSum.Aggregate(new[]
        {
            "ok 7",
            "missing-value",
            "bad nope",
            "too many 3 tokens",
            "negative -1",
            "also-ok 0"
        });

        Assert(rows.Count == 2, "malformed line count");
        Assert(rows[0].Label == "ok", "valid line retained");
        Assert(rows[1].Label == "also-ok", "zero value retained");
    }

    private static void EmptyInputIsNone()
    {
        var rows = TimeSum.Aggregate(Array.Empty<string>());
        Assert(rows.Count == 0, "empty input");
        Assert(TimeSum.Format(rows) == "timesum-cs: none" + Environment.NewLine, "empty output");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new Exception("failed: " + message);
        }
    }
}
