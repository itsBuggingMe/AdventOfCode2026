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

    public static string Day3Part1(string input) => ((Func<int, string>)
        ((int stride) => input
            .Index()
            .Where(t => t.Item == '#')
            .Select(t => (Pos: Math.DivRem(t.Index, stride), t.Item))
            .SelectMany(t => Enumerable.Range(t.Pos.Remainder + 1, stride)
            .Index()
            .Where(u => ((uint)(t.Pos.Remainder + u.Index + 1) < stride - 1 &&
                        (uint)(t.Pos.Remainder + u.Index + 1 + t.Pos.Quotient * stride) < input.Length ? input[t.Pos.Remainder + u.Index + 1 + t.Pos.Quotient * stride] : '\0') == '#' &&
                        ((uint)t.Pos.Remainder < stride - 1 &&
                        (uint)(t.Pos.Remainder + (t.Pos.Quotient + u.Index + 1) * stride) < input.Length ? input[t.Pos.Remainder + (t.Pos.Quotient + u.Index + 1) * stride] : '\0') == '#' &&
                        ((uint)(t.Pos.Remainder + u.Index + 1) < stride - 1 &&
                        (uint)(t.Pos.Remainder + u.Index + 1 + (t.Pos.Quotient + u.Index + 1) * stride) < input.Length ? input[t.Pos.Remainder + u.Index + 1 + (t.Pos.Quotient + u.Index + 1) * stride] : '\0') == '#'))
            .Count()
            .ToString()))(input.IndexOf('\n') + 1);

    public static string Day3Part2(string input)
    {
        int stride = input.IndexOf('\n') + 1;
        int count = 0;

        int arm = Math.Max(stride - 1, input.Length / stride + 1);

        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] != '#') continue;
            
            var (y, x) = Math.DivRem(i, stride);

            for (int sideLen = 1; sideLen < arm; sideLen++)
            {
                for (int a = 0; a < sideLen; a++)
                {
                    int s = sideLen - a;

                    if (Index(x + s, y + a) == '#' &&
                        Index(x - a + s, y + s + a) == '#' &&
                        Index(x - a, y + s) == '#')
                    {
                        count++;
                    }
                }
            }
        }
        char Index(int x, int y) => (uint)x < (uint)(stride - 1) && (uint)(x + y * stride) < (uint)input.Length ? input[x + y * stride] : '\0';
        return count.ToString();
    }
    
    public static string Day4Part1(string input) => input
        .Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Sum(s => s.All(c => c == '?') ? 1 : Enumerable.Range(1, s.Length - 1)
                .First(i => s.Index().GroupBy(t => t.Index % i).All(g => g.Select(s => s.Item).ToHashSet().Count < 3))
                )
        .ToString();

    public static string Day4Part2(string input) => ((Func<string, string>)(
        (s) => Enumerable.Range(1, s.Length - 1)
                .First(i => s.Index().GroupBy(t => t.Index % i).All(g => g.Select(s => s.Item).ToHashSet().Count < 3))
                .ToString()
        ))(input.Replace("\n", ""));
}
