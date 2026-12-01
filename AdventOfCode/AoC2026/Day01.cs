using Challenge.Solvers;
using Challenge.Solvers.Specialized;
using Challenge.Utils.Extensions.ValueEnumerables;
using ZLinq;

namespace AdventOfCode.AoC2026;

/// <summary>
/// Solver for 2026 Day 1
/// </summary>
[Solver(2026, 1)]
public sealed class Day01 : ArraySolver<int>
{
    /// <inheritdoc />
    public override void Run()
    {
        int[] values = this.Data
                           .GroupBy(v => v)
                           .OrderBy(g => g.Count())
                           .Select(g => g.Key)
                           .ToArray();

        int result = values.TakeLast(3).Multiply();
        LogAnswer(result);

        result = values.Take(3).Multiply();
        LogAnswer(result);
    }

    /// <inheritdoc />
    protected override int ConvertLine(string line) => int.Parse(line);
}
