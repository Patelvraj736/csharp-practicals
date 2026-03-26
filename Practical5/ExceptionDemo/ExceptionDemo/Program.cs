namespace ExceptionHandling;
class ExceptionDemo
{
    static void Main()
    {
        int[] arr = new int[5];

        //taking user input for array
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write($"Enter element for index {i} : ");

            if (int.TryParse(Console.ReadLine(), out int result))
            {
                arr[i] = result;
            }
            else
            {
                Console.WriteLine("Enter Valid Number");
                i--;
            }
        }

        //generating exception for indexoutofrange
        try
        {
            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine($"Value at index {i} is {arr[i]}");
            }
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("This is Finally block");
        }
    }
}
