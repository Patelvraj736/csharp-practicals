namespace DebuggingApplication;
class Program
{
    static void Main()
    {
        Console.WriteLine("Enter string input");
        string? userResponse = Console.ReadLine();

        if (Convert.ToBoolean(int.Parse(userResponse!)))
        {
            Console.WriteLine("The entered value is integer");
        }
    }
}