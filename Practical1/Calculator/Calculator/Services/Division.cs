namespace Calculator.Services;

public class Division
{
    /// <summary>
    /// division method
    /// </summary>
    /// <param name="num1"></param>
    /// <param name="num2"></param>
    /// <returns></returns>
    /// <exception cref="DivideByZeroException"></exception>
    public static double Divide(double num1, double num2)
    {
        if (num2 == 0)
        {
            throw new DivideByZeroException("Cannot Divide By Zero");
        }
        return num1 / num2;
    }
}
