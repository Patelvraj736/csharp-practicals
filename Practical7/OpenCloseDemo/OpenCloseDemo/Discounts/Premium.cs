using OpenCloseDemo.Interfaces;

namespace OpenCloseDemo.Discounts
{
    public class Premium : IDiscount
    {
        /// <summary>
        /// Premium discount
        /// </summary>

        public double CalculateDiscount(double price)
        {
            return price * 0.3;
        }
    }

}
