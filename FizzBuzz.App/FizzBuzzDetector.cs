using System;
using System.Text;

namespace FizzBuzz;

/// <summary>
/// Holds the output string and the total replacement count returned by
/// <see cref="FizzBuzzDetector.GetOverlappings"/>.
/// </summary>
public class Result
{
    public string Output { get; set; } = string.Empty;
    public int Count { get; set; }
}

/// <summary>
/// Processes the input string using a single "while" loop to identify words and build the modified output.
/// It uses a single "StringBuilder" to construct the result efficiently while preserving the original
/// whitespace and punctuation. For each word it identifies the start and end positions, checks whether it
/// contains at least one alphanumeric character, increments the word counter, and uses a switch expression
/// to pick the replacement: every 3rd word "Fizz", every 5th word "Buzz", every 15th word "FizzBuzz".
/// The replacement count is incremented once for each modified word.
/// </summary>
public class FizzBuzzDetector
{
    private const int MinLength = 7;
    private const int MaxLength = 100;

    /// <summary>
    /// Returns a "Result" object containing the output string and the total replacement count.
    /// Runs in O(n) time and O(n) space.
    /// </summary>
    /// <param name="input">The input string to process, between 7 and 100 characters long.</param>
    /// <returns>The modified output string and the number of words that were replaced.</returns>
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
