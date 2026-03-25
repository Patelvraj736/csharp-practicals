using BankingSystem.Accounts;

namespace BankingSystem.interfaces

{
    public interface ITrans
    {
        void Deposit(Account account, decimal amount);
        void Withdraw(Account account,decimal amount);
    }
}
