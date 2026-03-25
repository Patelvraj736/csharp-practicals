using DependencyInversionDemo.Services;
using DependencyInversionDemo.Classes;

namespace DependencyInversionDemo
{
    public class Program
    {
        static void Main()
        {
            CreditCard creditCard = new CreditCard();
            PaymentProcess paymentProcess = new PaymentProcess(creditCard);
            paymentProcess.ExecutePayment(500);
        }
    }
}