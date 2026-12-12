using System;
using System.IO;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("usage: timesum-cs <log-file>");
            return 2;
        }

        try
        {
            var rows = TimeSum.Aggregate(File.ReadLines(args[0]));
            if (rows.Count == 0)
            {
                Console.Write(TimeSum.Format(rows));
                return 0;
            }

            Console.Write(TimeSum.Format(rows));

            return 0;
        }
        catch (Exception exception) when (
            exception is IOException ||
            exception is UnauthorizedAccessException ||
            exception is ArgumentException ||
            exception is NotSupportedException)
        {
            Console.Error.WriteLine($"timesum-cs: cannot open file: {args[0]}");
            return 2;
        }
    }
}
