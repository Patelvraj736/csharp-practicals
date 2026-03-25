using BankingSystem.Models;

namespace BankingSystem.Accounts
{
    public class CurrentAccount : Account
    {
        public CurrentAccount(AccountDetail accountDetail) : base(accountDetail) { }

        /// <summary>
        /// Calculate interest
        /// </summary>
        public override void CalculateInterest()
        {
            decimal interest = Balance * 0.05m;
            Console.WriteLine($"So interest of your balance {Balance} is {interest}");
        }
    }
}
