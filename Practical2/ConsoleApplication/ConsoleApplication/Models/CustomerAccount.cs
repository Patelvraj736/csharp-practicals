namespace ConsoleApplication.Models
{
    class CustomerAccount
    {
        public string BankName { get; set; }
        public long CustomerAccountNo { get; set; }
        public string CustomerName { get; set; }

        public CustomerAccount(long customerAccountNo, string customerName)
        {
            this.CustomerAccountNo = customerAccountNo;
            this.CustomerName = customerName;
        }

        /// <summary>
        /// printing customer details
        ///</summary>
        public void PrintInfo()
        {
            Console.WriteLine($"CustomerName is {CustomerName} , having account in {BankName} with accountnumber {CustomerAccountNo}");
        }
    }
}
