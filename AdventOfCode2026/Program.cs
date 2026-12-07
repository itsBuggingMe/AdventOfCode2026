using AdventOfCode2026;

int dayToRun = args.Length > 0 && int.TryParse(args[0], out int day) ?
    day : Directory.EnumerateFiles("days").Select(f => int.Parse(Path.GetFileNameWithoutExtension(f))).Max()
    ;

int partToRun = args.Length > 1 && int.TryParse(args[1], out int part) ?
    part : typeof(Days).GetMethod($"Day{dayToRun}Part2") is null ? 1 : 2
    ;

Func<string, string> method = typeof(Days)
    .GetMethod($"Day{dayToRun}Part{partToRun}")?
    .CreateDelegate(typeof(Func<string, string>)) as Func<string, string>
    ?? throw new Exception("No method found for the specified day or part.");

string? result = null;

new Thread(() =>
{
    result = method(File.ReadAllText(Path.Combine("days", $"{dayToRun}.txt")).ReplaceLineEndings("\n"));
}, 5_000_000).Start();

while (result is null)
    Thread.Yield();

Console.WriteLine(result);