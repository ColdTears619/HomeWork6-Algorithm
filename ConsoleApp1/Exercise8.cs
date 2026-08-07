namespace Exercises;

public static class Exercise8
{
    public static void Run()
    {
        Console.Write("Enter positive integers separated by spaces: ");

        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("False");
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

        Array.Sort(numbers);

        for (int i = 0; i < numbers.Length - 2; i++)
        {
            if (numbers[i] + numbers[i + 1] > numbers[i + 2])
            {
                Console.WriteLine("True");
                return;
            }
        }

        Console.WriteLine("False");
    }
}