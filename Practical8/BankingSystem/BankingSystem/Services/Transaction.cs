using BankingSystem.Accounts;
using BankingSystem.interfaces;

namespace BankingSystem.Services
{
    public class Transaction : ITrans
    {
        /// <summary>
        /// Deposit methods 
        /// </summary>

        public void Deposit(Account account ,decimal amount)
        {
            account.Balance += amount;
            Console.WriteLine($"you deposited amount {amount} and now available balance is {account.Balance}");
        }
        public void Deposit(Account account,decimal amount, string note)
        {
            account.Balance += amount;
            Console.WriteLine($"you deposited amount {amount} and now available balance is {account.Balance}. Note : {note}");
        }
        /// <summary>
        /// Withdraw amount
        /// </summary>
        public virtual void Withdraw(Account account, decimal amount)
        {
            if(amount <= 0)
            {
                Console.WriteLine("invalid amount");
            }
            else if(amount >= account.Balance)
            {
                Console.WriteLine("cannot withdraw as available balance is low");
            }
            else if(account is FixedDepositAccount fix && !fix.isFixed)
            {
                Console.WriteLine("deposit not yet fixed");
            }
            else
            {
                account.Balance -= amount;
                Console.WriteLine($"you withdrawed {amount} and now balance is {account.Balance}");
            }
            
        }
    }
}
