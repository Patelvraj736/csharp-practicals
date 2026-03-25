
namespace Calculator.Services
{
    public class Division
    {
        public static double Divide(double num1, double num2)
        {
            if (num2 == 0)
            {
                throw new DivideByZeroException("Cannot Divide By Zero");
            }
            return num1 / num2;
        }
    }
}
