using Challenge.Collections;
using Challenge.Solvers;
using Challenge.Solvers.Specialized;
using Challenge.Utils.Extensions.Ranges;

namespace AdventOfCode.AoC2026;

/// <summary>
/// Solver for 2026 Day 4
/// </summary>
[Solver(2026, 4)]
public sealed class Day04 : ArraySolver<string>
{
    private static readonly Counter<char> Counter = new();

    /// <inheritdoc />
    /// ReSharper disable once CognitiveComplexity
    public override void Run()
    {
        int totalInstructions = this.Data.Sum(b => GetMinInstructions(b));
        LogAnswer(totalInstructions);

        string barcode = this.Data.JoinToString(string.Empty);
        totalInstructions = GetMinInstructions(barcode);
        LogAnswer(totalInstructions);
    }

    private static int GetMinInstructions(ReadOnlySpan<char> template)
    {
        Counter.Clear();
        Counter.AddRange(template);
        if (Counter.Count is 1 || Counter.Count is 2 && Counter.Contains('?')) return 1;

        Span<char> buffer = stackalloc char[template.Length];
        foreach (int size in 2..template.Length)
        {
            Span<char> instructions = buffer[..size];
            template[..size].CopyTo(instructions);

            if (CheckInstructions(instructions, template)) return size;
        }

        return template.Length;
    }

    private static bool CheckInstructions(Span<char> instructions, ReadOnlySpan<char> template)
    {
        int start;
        ReadOnlySpan<char> current;
        int size = instructions.Length;
        for (start = instructions.Length; start + size <= template.Length; start += size)
        {
            current = template.Slice(start, size);
            foreach (int i in ..size)
            {
                ref char instruction = ref instructions[i];
                char value = current[i];
                switch (instruction, value)
                {
                    case (_, '?'):
                        break;

                    case ('?', _):
                        instruction = value;
                        break;

                    case { } when instruction == value:
                        break;

                    default:
                        return false;
                }
            }
        }

        if (start == template.Length) return true;

        current = template[start..];
        foreach (int i in ..current.Length)
        {
            char instruction = instructions[i];
            char value = current[i];
            switch (instruction, value)
            {
                case (_,   '?'):
                case ('?', _):
                case { } when instruction == value:
                    break;

                default:
                    return false;
            }
        }

        return true;
    }

    /// <inheritdoc />
    protected override string ConvertLine(string line) => line;
}
