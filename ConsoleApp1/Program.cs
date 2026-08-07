namespace Exercises;

class Program
{
    static void Main(string[] args)
    {
        RunExercise("Exercise 1 - Fibonacci Sequence", Exercise1.Run);
        RunExercise("Exercise 2 - Prime Number", Exercise2.Run);
        RunExercise("Exercise 3 - Longest Increasing Sequence", Exercise3.Run);
        RunExercise("Exercise 4 - Two Sum", Exercise4.Run);
        RunExercise("Exercise 5 - Number To English", Exercise5.Run);
        RunExercise("Exercise 6 - First Non-Repeating Character", Exercise6.Run);
        RunExercise("Exercise 7 - Reverse Integer", Exercise7.Run);
        RunExercise("Exercise 8 - Triangle From Array", Exercise8.Run);
        RunExercise("Exercise 9 - Valid Parentheses", Exercise9.Run);
        RunExercise("Exercise 10 - Maximum Product Of Three Numbers", Exercise10.Run);

        Console.WriteLine("\nAll exercises finished.");
    }

    static void RunExercise(string title, Action exercise)
    {
        Console.Clear();

        Console.WriteLine("======================================");
        Console.WriteLine(title);
        Console.WriteLine("======================================\n");

        exercise();

        Console.WriteLine("\nPress ENTER to continue...");
        Console.ReadLine();
    }
}