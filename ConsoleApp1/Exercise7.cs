namespace Exercises;

public static class Exercise7
{
    public static void Run()
    {
        Console.Write("Enter an integer: ");

        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        int result = 0;

        while (number != 0)
        {
            int digit = number % 10;
            number /= 10;

            if (result > int.MaxValue / 10 ||
                result < int.MinValue / 10)
            {
                Console.WriteLine("0");
                return;
            }

            result = result * 10 + digit;
        }

        Console.WriteLine($"Reversed number: {result}");
    }
}