using BankingSystem.Models;

namespace BankingSystem.Accounts
{
    public sealed class FixedDepositAccount : Account
    {
        public bool isFixed = false;
        public FixedDepositAccount(AccountDetail accountDetail, bool isFixed) : base(accountDetail)
        {
            this.isFixed = isFixed;
        }

        /// <summary>
        /// Calculate interest 
        /// </summary>
        public override void CalculateInterest()
        {
            decimal interest = Balance * 0.4m;
            Console.WriteLine($"So interest of your fixedDeposit {Balance} is {interest}");
        }
    }
}
