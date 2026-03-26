using Calculator.Services;
namespace Calculator;

class Program
{
    static void Main()
    {
        double num1 = 0;
        double num2 = 0;

        //focus for format exception as only numeric will allowed
        try
        {
            Console.Write("Enter first number: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second number: ");
            num2 = Convert.ToDouble(Console.ReadLine());
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine($"The Sum of {num1} and {num2} is {Addition.Add(num1, num2)}");

        Console.WriteLine($"The Subtraction of {num1} and {num2} is {Subtraction.Subtract(num1, num2)}");

        Console.WriteLine($"The Multiplication of {num1} and {num2} is {Multiplication.Multiply(num1, num2)}");
          
        // this handles dividezero exception
        try
        {
            Console.WriteLine($"The Division of {num1} and {num2} is {Division.Divide(num1, num2)}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}