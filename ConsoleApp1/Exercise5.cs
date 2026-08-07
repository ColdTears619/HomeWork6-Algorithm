namespace Exercises;

public static class Exercise5
{
    private static readonly string[] Ones =
    {
        "",
        "One",
        "Two",
        "Three",
        "Four",
        "Five",
        "Six",
        "Seven",
        "Eight",
        "Nine",
        "Ten",
        "Eleven",
        "Twelve",
        "Thirteen",
        "Fourteen",
        "Fifteen",
        "Sixteen",
        "Seventeen",
        "Eighteen",
        "Nineteen"
    };

    private static readonly string[] Tens =
    {
        "",
        "",
        "Twenty",
        "Thirty",
        "Forty",
        "Fifty",
        "Sixty",
        "Seventy",
        "Eighty",
        "Ninety"
    };

    public static void Run()
    {
        Console.Write("Enter a number between 1 and 9999: ");

        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        if (number < 1 || number > 9999)
        {
            Console.WriteLine("Number must be between 1 and 9999.");
            return;
        }

        Console.WriteLine($"\n{number} = {ConvertToWords(number)}");
    }

    private static string ConvertToWords(int number)
    {
        if (number < 20)
            return Ones[number];

        if (number < 100)
        {
            return Tens[number / 10] +
                   (number % 10 != 0
                       ? " " + Ones[number % 10]
                       : "");
        }

        if (number < 1000)
        {
            return Ones[number / 100] +
                   " Hundred" +
                   (number % 100 != 0
                       ? " " + ConvertToWords(number % 100)
                       : "");
        }

        return Ones[number / 1000] +
               " Thousand" +
               (number % 1000 != 0
                   ? " " + ConvertToWords(number % 1000)
                   : "");
    }
}