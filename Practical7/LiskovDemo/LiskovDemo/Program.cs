using LiskovDemo.AccountType;

namespace LiskovDemo{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("RegularAccount :");
            RegularAccount account = new RegularAccount();
            account.Deposit(1000);
            account.Deposit(500);
            account.Withdraw(900);
            account.Withdraw(800);
            Console.WriteLine();
        }
    }
}