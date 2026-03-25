
namespace BankingSystem.Models
{
    public class AccountDetail
    {
        public string AccountHolderName { get; set; }
        public long AccountNo { get; set; }
        public AccountDetail(string accountHolderName, long accountNo)
        {
            this.AccountNo = accountNo;
            this.AccountHolderName = accountHolderName;
        }
    }
}
