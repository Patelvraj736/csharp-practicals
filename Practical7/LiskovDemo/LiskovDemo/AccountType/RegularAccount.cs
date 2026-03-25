using LiskovDemo.AbstractClass;

namespace LiskovDemo.AccountType
{
    public class RegularAccount : Bank
    {
        /// <summary>
        /// Withdraw amount
        /// </summary>
        public override void Withdraw(double amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Insufficient Balance");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Amount Withdrawed {amount} .Now Available Balance {balance}");
            }
        }
    }
}
