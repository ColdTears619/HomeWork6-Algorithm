namespace Exercises;

public static class Exercise1
{
    public static void Run()
    {
        Console.Write("Enter n: ");

        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        long first = 0;
        long second = 1;

        Console.WriteLine("\nFibonacci Sequence:");

        for (int i = 0; i < n; i++)
        {
            Console.Write(first);

            if (i < n - 1)
                Console.Write(", ");

            long next = first + second;
            first = second;
            second = next;
        }

        Console.WriteLine();
    }
}