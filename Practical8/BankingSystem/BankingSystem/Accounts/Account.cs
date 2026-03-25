using BankingSystem.Models;

namespace BankingSystem.Accounts
{
    public abstract class Account
    {
        public AccountDetail accountDetail;
        private decimal balance;

        public decimal Balance
        {
            get { return balance; }
            set
            {
                if (value >= 0)
                {
                    balance = value;
                }
                else
                {
                    throw new Exception("balance should above or equal to 0");
                }
            }

        }
        public Account(AccountDetail accountDetail)
        {
            this.accountDetail = accountDetail;
            Balance = 0;
        }
        public abstract void CalculateInterest();
    }
}
