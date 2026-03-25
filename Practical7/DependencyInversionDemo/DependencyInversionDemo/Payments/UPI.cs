using DependencyInversionDemo.Interfaces;

namespace DependencyInversionDemo.Classes
{

    public class UPI : IPayment
    {
        /// <summary>
        /// Process Payment method
        /// </summary>
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Paid amount {amount} via UPI card");
        }
    }
}
