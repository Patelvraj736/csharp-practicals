using DependencyInversionDemo.Interfaces;

namespace DependencyInversionDemo.Services
{

    public class PaymentProcess
    {
        private IPayment paymentMethod;
        public PaymentProcess(IPayment paymentMethod)
        {
            this.paymentMethod = paymentMethod;
        }
        /// <summary>
        /// assign which payment class will execute
        /// </summary>
        public void ExecutePayment(decimal amount)
        {
            paymentMethod.ProcessPayment(amount);
        }

    }
}
