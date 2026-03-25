using OpenCloseDemo.Interfaces;

namespace OpenCloseDemo.Discounts
{
    public class Regular : IDiscount
    {
        /// <summary>
        /// Regular Discount
        /// </summary>

        public double CalculateDiscount(double price)
        {
            return price * 0.1;
        }
    }
}
