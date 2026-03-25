using ConsoleApplication.Models;

namespace ConsoleApplication
{
    class Program
    {
        static void Main()
        {

            CustomerAccount vraj = new CustomerAccount(9558682784, "Vraj");
            vraj.BankName = "SBI";

            vraj.printInfo();
        }
    }

}