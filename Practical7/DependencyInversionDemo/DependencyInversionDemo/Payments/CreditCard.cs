using DependencyInversionDemo.Interfaces;
namespace DependencyInversionDemo.Classes
{
    public class CreditCard : IPayment
    {
        /// <summary>
        /// Process Payment method
        /// </summary>
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Paid amount {amount} via credit card");
        }
    }
}
