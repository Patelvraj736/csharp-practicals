
using OpenCloseDemo.Interfaces;

namespace OpenCloseDemo.Services
{
    public class HandleDiscount
    {
        private IDiscount discount;
        public HandleDiscount(IDiscount discount)
        {
            this.discount = discount;
        }
        /// <summary>
        /// calculate discount
        /// </summary>

        public double CalculateDiscount(double price)
        {
            return discount.CalculateDiscount(price);
        }

    }
}
