using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Challenge.Solvers;
using Challenge.Utils;
using Challenge.Utils.Extensions.Collections;
using Challenge.Utils.Extensions.Enums;
using Challenge.Utils.Extensions.Numbers;
using Challenge.Utils.Extensions.Ranges;
using Challenge.Utils.Extensions.Strings;

namespace AdventOfCode.AoC2026;

/// <summary>
/// Solver for 2026 Day 5
/// </summary>
[Solver(2026, 5)]
public sealed partial class Day05 : Solver<ImmutableArray<Day05.Button>>
{
    public enum ButtonType
    {
        NONE,
        APPEND,
        MULTIPLY,
        DIVIDE,
        REPLACE,
        OCTAL,
        BACK
    }

    public readonly record struct Button
    {
        public ButtonType Type { get; } = ButtonType.NONE;

        public int Value { get; }

        public char Replace { get; }

        public Button(string data)
        {
            ReadOnlySpan<char> dataSpan = data;
            switch (dataSpan)
            {
                case [char value]:
                    this.Type  = ButtonType.APPEND;
                    this.Value = value.AsIndex;
                    break;

                case ['*', char value]:
                    this.Type  = ButtonType.MULTIPLY;
                    this.Value = value.AsIndex;
                    break;

                case ['/', char value]:
                    this.Type  = ButtonType.DIVIDE;
                    this.Value = value.AsIndex;
                    break;

                case [char value, '-', '>', char replace]:
                    this.Type    = ButtonType.REPLACE;
                    this.Value   = value.AsIndex;
                    this.Replace = replace;
                    break;

                case "oct":
                    this.Type  = ButtonType.OCTAL;
                    break;

                case "bksp":
                    this.Type  = ButtonType.BACK;
                    break;
            }
        }

        public bool TryApply(int value, out int result)
        {
            switch (this.Type)
            {
                case ButtonType.NONE:
                    result = value;
                    return true;

                case ButtonType.APPEND:
                    result = (value * 10) + this.Value;
                    break;

                case ButtonType.MULTIPLY:
                    result = value * this.Value;
                    break;

                case ButtonType.DIVIDE:
                    result = value / this.Value;
                    break;

                case ButtonType.REPLACE:
                {
                    Span<char> data = stackalloc char[value.DigitCount];
                    value.TryFormat(data, out int size);

                    char toReplace = this.Value.AsAsciiDigit;
                    foreach (int i in ..size)
                    {
                        ref char current = ref data[i];
                        if (current == toReplace)
                        {
                            current = this.Replace;
                        }
                    }

                    result = int.Parse(data);
                    break;
                }

                case ButtonType.OCTAL:
                    result = int.Parse(System.Convert.ToString(value, 8));
                    break;

                case ButtonType.BACK:
                    result = value / 10;
                    break;

                default:
                    throw this.Type.Invalid();
            }

            if (result.DigitCount <= DISPLAY_SIZE) return true;

            result = value;
            return false;

        }
    }

    private const int BUTTONS_USED = 3;
    private const int DISPLAY_SIZE = 4;

    [GeneratedRegex(@"\[(.+?)\]")]
    private static partial Regex Matcher { get; }

    /// <inheritdoc />
    /// ReSharper disable once CognitiveComplexity
    public override void Run()
    {
        HashSet<int> results = [0];
        int resultsSum = 0;

        Queue<int> toCheck     = [];
        Queue<int> toCheckNext = [];
        toCheck.Enqueue(0);

        foreach (int _ in ..BUTTONS_USED)
        {
            resultsSum += CheckValues(ref toCheck, ref toCheckNext, results);
        }

        LogAnswer(resultsSum);

        while (!toCheck.IsEmpty)
        {
            resultsSum += CheckValues(ref toCheck, ref toCheckNext, results);
        }

        LogAnswer(resultsSum);
    }

    private int CheckValues(ref Queue<int> toCheck, ref Queue<int> toCheckNext, HashSet<int> results)
    {
        int resultsSum = 0;
        while (toCheck.TryDequeue(out int value))
        {
            foreach (Button button in this.Data)
            {
                if (!button.TryApply(value, out int result) || !results.Add(result)) continue;

                toCheckNext.Enqueue(result);
                resultsSum += result;
            }
        }

        SwapUtils.Swap(ref toCheck, ref toCheckNext);
        return resultsSum;
    }

    /// <inheritdoc />
    protected override ImmutableArray<Button> Convert(string[] rawInput)
    {
        RegexFactory<Button> factory = new(Matcher);
        return [..factory.ConstructObjects(rawInput[0])];
    }
}
