namespace AdventOfCode2026;

internal class Days
{
    public static string Day1Part1(string input) => input
        .Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Select(int.Parse)
        .GroupBy(i => i)
        .OrderBy(g => -g.Count())
        .Take(3)
        .Aggregate(1, (a, b) => a * b.Key)
        .ToString();

    public static string Day1Part2(string input) => input
        .Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Select(int.Parse)
        .GroupBy(i => i)
        .OrderBy(g => g.Count())
        .Take(3)
        .Aggregate(1, (a, b) => a * b.Key)
        .ToString();

    public static string Day2Part1(string input) => input
        .Select(c => "roygbv".IndexOf(c))
        .Where(i => i >= 0)
        .Aggregate(1, (acc, i) => acc % 6 >= i ? acc + i - acc % 6 + 6 : acc / 6 * 6 + i)
        .ToString();

    public static string Day2Part2(string input) => input
        .Select(c => "oygbvr".IndexOf(c))
        .OrderBy(i => -i)
        .Where(i => i >= 0)
        .Aggregate(1, (acc, i) => acc % 6 >= i ? acc + i - acc % 6 + 6 : acc / 6 * 6 + i, i => i + 1)
        .ToString();

    public static string Day3Part1(string input) => input
        .ToString();
}
