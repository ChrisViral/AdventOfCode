using System.Collections.Frozen;
using Challenge.Solvers;
using ZLinq;

namespace AdventOfCode.AoC2026;

/// <summary>
/// Solver for 2026 Day 2
/// </summary>
[Solver(2026, 2)]
public sealed class Day02 : Solver<string>
{
    private const string ORDER = "roygbv";
    private static readonly FrozenDictionary<char, int> Waypoints = ORDER.Index().ToFrozenDictionary(p => p.Item, p => p.Index);

    /// <inheritdoc />
    public override void Run()
    {
        int position = 0;
        int distance = 0;
        foreach (int nextPosition in this.Data.Select(next => Waypoints[next]))
        {
            distance += nextPosition - position;
            if (nextPosition <= position)
            {
                distance += ORDER.Length;
            }
            position = nextPosition;
        }
        LogAnswer(distance);

        int lastPosition = ORDER.Index()
                                .Skip(1)
                                .FirstOrDefault(p => this.Data.Contains(p.Item))
                                .Index;
        distance = (this.Data.Length * ORDER.Length) - (ORDER.Length - lastPosition);
        LogAnswer(distance);
    }

    /// <inheritdoc />
    protected override string Convert(string[] rawInput) => rawInput[0];
}
