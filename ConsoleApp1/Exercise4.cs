namespace Exercises;

public static class Exercise4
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
            Console.WriteLine("Invalid array.");
            return;
        }

        Console.Write("Enter target: ");

        if (!int.TryParse(Console.ReadLine(), out int target))
        {
            Console.WriteLine("Invalid target.");
            return;
        }

        Dictionary<int, int> values = new();

        for (int i = 0; i < numbers.Length; i++)
        {
            int required = target - numbers[i];

            if (values.TryGetValue(required, out int previousIndex))
            {
                Console.WriteLine(
                    $"Found: {required} + {numbers[i]} = {target}"
                );

                Console.WriteLine(
                    $"Indexes: {previousIndex}, {i}"
                );

                return;
            }

            if (!values.ContainsKey(numbers[i]))
            {
                values.Add(numbers[i], i);
            }
        }

        Console.WriteLine("No two numbers found.");
    }
}