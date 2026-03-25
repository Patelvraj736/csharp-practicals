using LiskovDemo.AbstractClass;

namespace LiskovDemo.AccountType
{
    public class FixedDeposit : Bank
    {
        private bool termEnd = false;
        public override void Withdraw(double amount)
        {
            if (!termEnd)
            {
                Console.WriteLine("cannot withdraw active deposit");
            }
            else if (balance >= amount)
            {
                balance -= amount;
                Console.WriteLine($"Amount Withdrawed {amount} .Now Available Balance {balance}");
            }
            else
            {
                Console.WriteLine("insufficient balance");
            }
        }
    }
}
