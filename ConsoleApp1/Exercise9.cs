namespace Exercises;

public static class Exercise9
{
    public static void Run()
    {
        Console.Write("Enter parentheses string: ");

        string? input = Console.ReadLine();

        if (input == null)
            return;

        Stack<char> stack = new();

        foreach (char c in input)
        {
            switch (c)
            {
                case '(':
                case '[':
                case '{':
                    stack.Push(c);
                    break;

                case ')':
                    if (stack.Count == 0 || stack.Pop() != '(')
                    {
                        Console.WriteLine("False");
                        return;
                    }
                    break;

                case ']':
                    if (stack.Count == 0 || stack.Pop() != '[')
                    {
                        Console.WriteLine("False");
                        return;
                    }
                    break;

                case '}':
                    if (stack.Count == 0 || stack.Pop() != '{')
                    {
                        Console.WriteLine("False");
                        return;
                    }
                    break;
            }
        }

        Console.WriteLine(stack.Count == 0 ? "True" : "False");
    }
}