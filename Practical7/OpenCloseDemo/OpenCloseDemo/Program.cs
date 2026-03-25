using OpenCloseDemo.Discounts;
using OpenCloseDemo.Services;
namespace OpenCloseDemo
{
    public class Program
    {
        static void Main()
        {
            Regular regular = new Regular();
            HandleDiscount discount = new HandleDiscount(regular);
            Console.WriteLine(discount.CalculateDiscount(50000));
        }
    }

}



