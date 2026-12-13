using System;
using System.Text;

namespace FizzBuzz;

public class Result
{
    public string Output { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class FizzBuzzDetector
{
    private const int MinLength = 7;
    private const int MaxLength = 100;

    public Result GetOverlappings(string input)
    {
        if (input == null)
            throw new ArgumentNullException(nameof(input));

        if (input.Length < MinLength || input.Length > MaxLength)
            throw new ArgumentOutOfRangeException(nameof(input));

        var output = new StringBuilder(input.Length);

        int wordCount = 0;
        int count = 0;
        int i = 0;

        while (i < input.Length)
        {
            if (char.IsWhiteSpace(input[i]))
            {
                output.Append(input[i++]);
                continue;
            }

            int start = i;

            while (i < input.Length && !char.IsWhiteSpace(input[i]))
                i++;

            int end = i;

            int coreStart = start;
            int coreEnd = end;

            while (coreStart < coreEnd &&
                   !char.IsLetterOrDigit(input[coreStart]))
                coreStart++;

            while (coreEnd > coreStart &&
                   !char.IsLetterOrDigit(input[coreEnd - 1]))
                coreEnd--;

            if (coreStart == coreEnd)
            {
                output.Append(input, start, end - start);
                continue;
            }

            wordCount++;

            string? replacement = (wordCount % 3, wordCount % 5) switch
            {
                (0, 0) => "FizzBuzz",
                (0, _) => "Fizz",
                (_, 0) => "Buzz",
                _ => null
            };

            if (replacement == null)
            {
                output.Append(input, start, end - start);
                continue;
            }

            output.Append(input, start, coreStart - start);
            output.Append(replacement);
            output.Append(input, coreEnd, end - coreEnd);

            count++;
        }

        return new Result
        {
            Output = output.ToString(),
            Count = count
        };
    }
}
