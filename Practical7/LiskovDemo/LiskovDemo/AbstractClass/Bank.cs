namespace LiskovDemo.AbstractClass
{
    public abstract class Bank
    {
        protected double balance;

        /// <summary>
        /// Deposit method and prints amount and balance
        /// </summary>
        /// <param name="amount"></param>
        public virtual void Deposit(double amount)
        {
            balance += amount;
            Console.WriteLine($"Deposit of Rs : {amount} and Current Balance is {balance}");
        }

        /// <summary>
        /// withdraw ammount
        /// </summary>
        /// <param name="amount"></param>
        public abstract void Withdraw(double amount);

        /// <summary>
        /// get balance
        /// </summary>
        public double Getbalance()
        {
            return balance;
        }
    }
}
