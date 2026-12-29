using System.Globalization;

namespace BookingHub.Web.Localization
{
    public static class PriceFormatter
    {
        /// <summary>
        /// Formats the price in the current culture, the fraction is shown only when there is one
        /// </summary>
        /// <param name="price">Amount</param>
        /// <param name="currencyCode">Code of the currency</param>
        public static string Format(decimal price, string currencyCode)
        {
            string format = decimal.Truncate(price) == price ? "N0" : "N2";

            return $"{price.ToString(format, CultureInfo.CurrentCulture)} {currencyCode}";
        }
    }
}
