using Challenge.Maths.Vectors;
using Challenge.Solvers;
using Challenge.Solvers.Specialized;
using Challenge.Utils.Extensions.Ranges;
using ZLinq;

namespace AdventOfCode.AoC2026;

/// <summary>
/// Solver for 2026 Day 3
/// </summary>
[Solver(2026, 3)]
public sealed class Day03 : GridSolver<bool>
{
    private const char TREE = '#';

    /// <inheritdoc />
    /// ReSharper disable once CognitiveComplexity
    public override void Run()
    {
        int squares = 0;
        int maxSide = Math.Min(this.Data.Width, this.Data.Height);
        foreach (Vector2<int> start in (this.Data.Dimensions - Vector2<int>.One).Enumerate())
        {
            if (!this.Data[start]) continue;

            int sideLimit = Math.Min(maxSide - start.X, maxSide - start.Y);
            foreach (int side in 1..sideLimit)
            {
                if (this.Data[start + (side, 0)]
                 && this.Data[start + (0,    side)]
                 && this.Data[start + (side, side)])
                {
                    squares++;
                }
            }
        }
        LogAnswer(squares);

        squares = 0;
        foreach (Vector2<int> start in (this.Data.Dimensions - Vector2<int>.One).Enumerate())
        {
            if (!this.Data[start]) continue;

            foreach (Vector2<int> side in Vector2<int>.EnumerateOver(maxSide - start.X, maxSide - start.Y))
            {
                if (side.X is 0) continue;

                Vector2<int> opposite = (-side.Y, side.X);
                if (this.Data[start + side]
                 && this.Data.IsPositionEqual(start + opposite, true)
                 && this.Data.IsPositionEqual(start + side + opposite, true))
                {
                    squares++;
                }
            }
        }
        LogAnswer(squares);
    }

    /// <inheritdoc />
    protected override bool[] LineConverter(string line) => line.Select(c => c is TREE).ToArray();
}
