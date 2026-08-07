namespace Exercises;

public static class Exercise6
{
    public static void Run()
    {
        Console.Write("Enter a string: ");
        string? text = Console.ReadLine();

        if (string.IsNullOrEmpty(text))
        {
            Console.WriteLine("-1");
            return;
        }

        Dictionary<char, int> counter = new();

        foreach (char c in text)
        {
            if (counter.ContainsKey(c))
                counter[c]++;
            else
                counter[c] = 1;
        }

        foreach (char c in text)
        {
            if (counter[c] == 1)
            {
                Console.WriteLine($"First non-repeating character: {c}");
                return;
            }
        }

        Console.WriteLine("-1");
    }
}