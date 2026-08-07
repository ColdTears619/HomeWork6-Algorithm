namespace Exercises;

public static class Exercise3
{
    public static void Run()
    {
        Console.Write("Enter numbers separated by spaces: ");

        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Array cannot be empty.");
            return;
        }

        int[] numbers;

        try
        {
            numbers = input
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();
        }
        catch
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        int bestStart = 0;
        int bestLength = 1;

        int currentStart = 0;
        int currentLength = 1;

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                currentLength++;
            }
            else
            {
                currentStart = i;
                currentLength = 1;
            }

            if (currentLength > bestLength)
            {
                bestLength = currentLength;
                bestStart = currentStart;
            }
        }

        Console.WriteLine("\nLongest Continuous Increasing Sequence:");

        for (int i = bestStart; i < bestStart + bestLength; i++)
        {
            Console.Write(numbers[i]);

            if (i < bestStart + bestLength - 1)
                Console.Write(", ");
        }

        Console.WriteLine();
        Console.WriteLine($"Length: {bestLength}");
    }
}