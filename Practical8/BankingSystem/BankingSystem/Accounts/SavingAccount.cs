using BankingSystem.Models;

namespace BankingSystem.Accounts
{
    public class SavingAccount : Account
    {
        public SavingAccount(AccountDetail accountDetail) : base(accountDetail) { }

        /// <summary>
        /// Calculate interest
        /// </summary>
        public override void CalculateInterest()
        {
            decimal interest = Balance * 0.2m;
            Console.WriteLine($"So interest of your balance {Balance} is {interest}");
        }
    }
}
