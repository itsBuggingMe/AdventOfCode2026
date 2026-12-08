using System.Collections;
using System.Diagnostics;
using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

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
                .First(i => s.Index().GroupBy(t => t.Index % i).All(g => g.Select(s => s.Item).Where(s => s != '?').Distinct().Count() == 1))
                )
        .ToString();

    // golf
    public static string Day4Part2(string i) =>
        (i = i.Replace("\n", "")).Select((_, l) => l + 1).First(l => i.Select((c, n) => n % l * (c - 63) + c).ToHashSet().Count < l) + "";

    public static string Day5Part1(string input)
    {
        Func<string, string>[] ops = input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s[1..^1])
            .Select(s => (Func<string, string>)(s switch
            {
                { Length: 1 } => t => int.Parse(t) == 0 ? s : t + s,
                { Length: 2 } when s[0] == '*' => t => (int.Parse(t) * (s[1] - '0')).ToString(),
                { Length: 2 } when s[0] == '/' => t => (int.Parse(t) / (s[1] - '0')).ToString(),
                "bksp" => t => t.Length == 1 ? "0" : t[..^1],
                "oct" => t => Convert.ToString(int.Parse(t), 8),
                { Length: 4 } when s[1] == '-' => t => t.Replace(s[0].ToString(), s[3].ToString()),
                _ => throw new NotImplementedException()
            })).Append(s => s).ToArray();

        var opts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Append("none").ToArray();

        return Enumerable.Range(0, (int)Math.Pow(ops.Length, 4))
            .Select(i => Enumerable.Range(0, 3).Aggregate((t: "0", i), (a, n) => (ops[a.i % ops.Length](a.t), a.i / ops.Length)))
            .Select(s => int.Parse(s.t))
            .Distinct()
            .Sum()
            .ToString();
    }

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
    public static string Day5Part2(string input)
    {
        var ops = input.Split(' ');

        HashSet<int> reachable = [];
        Func<int, int> r = null;
        r = t => t < 9999 & reachable.Add(t) ? ops.Sum(s => r(s switch
        {
            { Length: 3 } => t * 10 + (s[1] - '0'),
            _ when s[1] == '*' => t * (s[2] - '0'),
            { Length: 4 } => t / (s[2] - '0'),
            "[oct]" => int.Parse(Convert.ToString(t, 8)),
            "[bksp]" => t / 10,
            _ => int.Parse((t + "").Replace(s[1] + "", s[4] + "")),
        })) + t : 0;

        return r(0) + "";
    }

    private static (Dictionary<int, List<int>> Connections, Dictionary<int, int>[] Distances) Helper(string input)
    {
        Dictionary<int, List<int>> neighbors = [];
        foreach (var i in input.Split('\n'))
        {
            int del = i.IndexOf('-');
            int[] rhs = i[(del + 1)..].Split(',').Select(int.Parse).ToArray();
            int lhs = int.Parse(i[..del]);
            (CollectionsMarshal.GetValueRefOrAddDefault(neighbors, lhs, out _) ??= [])
                .AddRange(rhs);

            foreach (var to in rhs)
                (CollectionsMarshal.GetValueRefOrAddDefault(neighbors, to, out _) ??= [])
                    .Add(lhs);
        }

        Dictionary<int, int>[] distances = neighbors.Where(k => k.Value.Count == 2)
            .Select(k => Dfs(k.Key))
            .ToArray();

        Dictionary<int, int> Dfs(int start)
        {
            Dictionary<int, int> visited = [];
            visited.Add(start, 0);
            Queue<int> work = [];
            work.Enqueue(start);

            while (work.TryDequeue(out int res))
            {
                var depth = visited[res];
                foreach (var i in neighbors[res])
                {
                    if (visited.ContainsKey(i))
                        continue;

                    visited.Add(i, depth + 1);
                    work.Enqueue(i);
                }
            }

            return visited;
        }

        return (neighbors, distances);
    }

    public static string Day6Part1(string input)
    {
        var (neighbors, distances) = Helper(input);

        var corner = neighbors.First(n => n.Value.Count == 2);

        int distanceToCenter = (int)Math.Sqrt(neighbors.Count) - 1;

        return neighbors.First(p => distances.All(d => d[p.Key] == distanceToCenter)).Key.ToString();
    }

    public static string Day6Part2(string input)
    {
        var (neighbors, distances) = Helper(input);

        int sideLen = (int)Math.Sqrt(neighbors.Count);

        var fp = neighbors
            .Select(d => d.Key)
            .OrderBy(k => distances[0][k])
            .ThenBy(k => distances[1][k])
            .ThenBy(k => distances[2][k])
            .ThenBy(k => distances[3][k])
            .Aggregate((p: new Vector2(1, -1), d: new Dictionary<int, Vector2>()), (v, i) =>
            {
                v.p.X--;
                v.p.Y++;

                if (v.p.X < 0)
                {
                    v.p.X = v.p.Y - Math.Max(0, v.p.Y - sideLen + 1);
                    v.p.Y = Math.Max(0, v.p.Y - sideLen + 1);
                }

                if (v.p.Y >= sideLen)
                {
                    v.p.Y = v.p.X + 2;
                    v.p.X = sideLen - 1;
                }

                v.d[i] = v.p;

                return v;
            }).d;

        var x = Matrix3x2.Create(fp[1] - fp[3], fp[2] - fp[3], Vector2.Zero);
        var y = Matrix3x2.Create(new Vector2(-9, -5), new Vector2(-27, 24), Vector2.Zero);
        Debug.Assert(Matrix3x2.Invert(x, out var res));

        return (Vector2.Transform(fp[2026] - fp[3], res * y) + new Vector2(56, 35)).ToString();
    }

    public static string Day7Part1(string input)
    {
        Dictionary<string, Func<Vector2>> expr = null!;
        expr = input.Split('\n')
            .Select(s => s.Split(' ', ','))
            .Select(s => (s, i: s.Where(s => int.TryParse(s, out _)).Select(int.Parse).ToArray()))
            .DistinctBy(s => s.s[0])
            .ToDictionary(s => s.s[0], s => (Func<Vector2>)(s.s[2] switch
            {
                "at" => () => new Vector2(s.i[0], s.i[1]),
                "between" => () => 0.5f * (expr[s.s[^1]]() + expr[s.s[^3]]()),
                _ => () => expr[s.s[^1]]() + new Vector2(s.i[0], s.i[1]),
            }));

        return expr["SHOVEL"]().ToString();
    }

    public static string Day7Part2(string input)
    {
        var eqs = input.Split('\n')
            .Select(s => s.Split(' ', ','))
            .Select(s => (s, i: s.Where(s => int.TryParse(s, out _)).Select(int.Parse).ToArray()))
            .ToArray();

        var symbols = eqs.SelectMany(s => (string[])(s.s[2] switch
        {
            "at" => [s.s[0]],
            "between" => [s.s[0], s.s[^1], s.s[^3]],
            _ => [s.s[0], s.s[^1]]
        })).Distinct().Index().ToDictionary(k => k.Item, k => k.Index);

        int Solve(int axis)
        {

            double[,] matrix = new double[eqs.Length, symbols.Count + 1];

            for (int i = 0; i < eqs.Length; i++)
            {
                switch (eqs[i].s[2])
                {
                    case "at":
                        matrix[i, symbols.Count] = eqs[i].i[axis];
                        matrix[i, symbols[eqs[i].s[0]]] = 1;
                        break;
                    case "between":
                        matrix[i, symbols[eqs[i].s[5]]] = 0.5;
                        matrix[i, symbols[eqs[i].s[3]]] = 0.5;
                        matrix[i, symbols[eqs[i].s[0]]] = -1;
                        break;
                    default:
                        matrix[i, symbols.Count] = -eqs[i].i[axis];
                        matrix[i, symbols[eqs[i].s[^1]]] = 1;
                        matrix[i, symbols[eqs[i].s[0]]] = -1;
                        break;
                }
            }

            var res = rref(matrix);

            for (int i = 0; i < eqs.Length; i++)
                if (res[i, symbols["X"]] == 1)
                    return (int)res[i, symbols.Count];
            throw new Exception();
        }

        return $"{Solve(0)},{Solve(1)}";
    }

    // https://rosettacode.org/wiki/Reduced_row_echelon_form#C#
    private static double[,] rref(double[,] matrix)
    {
        int lead = 0, rowCount = matrix.GetLength(0), columnCount = matrix.GetLength(1);
        for (int r = 0; r < rowCount; r++)
        {
            if (columnCount <= lead) break;
            int i = r;
            while (matrix[i, lead] == 0)
            {
                i++;
                if (i == rowCount)
                {
                    i = r;
                    lead++;
                    if (columnCount == lead)
                    {
                        lead--;
                        break;
                    }
                }
            }
            for (int j = 0; j < columnCount; j++)
            {
                double temp = matrix[r, j];
                matrix[r, j] = matrix[i, j];
                matrix[i, j] = temp;
            }
            double div = matrix[r, lead];
            if (div != 0)
                for (int j = 0; j < columnCount; j++) matrix[r, j] /= div;
            for (int j = 0; j < rowCount; j++)
            {
                if (j != r)
                {
                    double sub = matrix[j, lead];
                    for (int k = 0; k < columnCount; k++) matrix[j, k] -= (sub * matrix[r, k]);
                }
            }
            lead++;
        }
        return matrix;
    }

    public static string Day8Part1(string input)
    {
        string[] parsed = input.Split('\n').Select(s => s.Split(' ')[^1]).ToArray();
        StringBuilder current = new(parsed[0]);
        int start = int.Parse(parsed[1]);
        int length = int.Parse(parsed[2]);

        for (int n = 1; current.Length <= start + length; n++)
        {
            for (int i = n - 1; i >= 0; i--)
                current.Append(current[n - 1 + i]);
        }

        return current.ToString().Substring(start - 1, length);
    }

    public static string Day8Part2(string input)
    {
        string[] parsed = input.Split('\n').Select(s => s.Split(' ')[^1]).ToArray();
        string seed = parsed[0];
        long start = int.Parse(parsed[1]) + 100000000000000;
        long length = int.Parse(parsed[2]);

        StringBuilder sb = new();
        for(long n = start; n < start + length; n++)
        {
            long index = n;
            do
            {
                long term = index <= seed.Length ? -1 :
                    (-1 + (int)Math.Sqrt(1 - 4 * 1 * -2 * (index - seed.Length - 1))) / 2;
                long termStartIndex = term * (term + 1) / 2 + seed.Length;
                index = 2 * term + 2 - index - termStartIndex;
            } while (index >= seed.Length);

            sb.Append(seed[(int)(index - 1 + seed.Length) % seed.Length]);
        }

        return sb.ToString();
    }
}