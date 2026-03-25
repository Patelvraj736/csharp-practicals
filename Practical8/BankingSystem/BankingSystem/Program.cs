using BankingSystem.Accounts;
using BankingSystem.Models;
using BankingSystem.Services;

namespace BankingSystem
{
    public class Program
    {
        static void Main()
        {
            Transaction transaction = new Transaction();
            AccountDetail detail = new AccountDetail("vraj", 9558682784);

            Account acc1 = new SavingAccount(detail);
            transaction.Deposit(acc1, 500);
            transaction.Deposit(acc1,1500, "fees paid");
            transaction.Deposit(acc1,1700);
            transaction.Withdraw(acc1,800);
            acc1.CalculateInterest();
            transaction.Withdraw(acc1,20000);

            Account acc2 = new CurrentAccount(detail);
            transaction.Deposit(acc2,300);
            transaction.Deposit(acc2,400, "fees paid");
            transaction.Withdraw(acc2,100);
            acc2.CalculateInterest();
            transaction.Withdraw(acc2,2000);

            Account acc3 = new FixedDepositAccount(detail, false);
            transaction.Deposit(acc3,500);
            acc3.CalculateInterest();
            transaction.Withdraw(acc3,200);

        }
    }
}