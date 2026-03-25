using ConsoleApplication.Models;

namespace ConsoleApplication
{
    class Program
    {
        static void Main()
        {

            CustomerAccount customer = new CustomerAccount(9558682784, "Vraj");
            customer.BankName = "SBI";

            customer.PrintInfo();
        }
    }

}