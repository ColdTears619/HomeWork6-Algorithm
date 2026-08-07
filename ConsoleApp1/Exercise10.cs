namespace Exercises;

public static class Exercise10
{
    public static void Run()
    {
        Console.Write("Enter integers separated by spaces: ");

        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Array is empty.");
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

        if (numbers.Length < 3)
        {
            Console.WriteLine("Need at least three numbers.");
            return;
        }

        Array.Sort(numbers);

        int n = numbers.Length;

        long product1 = (long)numbers[n - 1] *
                        numbers[n - 2] *
                        numbers[n - 3];

        long product2 = (long)numbers[0] *
                        numbers[1] *
                        numbers[n - 1];

        Console.WriteLine($"Maximum Product = {Math.Max(product1, product2)}");
    }
}