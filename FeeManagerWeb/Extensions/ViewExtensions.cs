using Microsoft.AspNetCore.Mvc.Rendering;
using FeeManagerWeb.Services;

namespace FeeManagerWeb.Extensions
{
    public static class ViewExtensions
    {
        public static string FormatCurrency(this IHtmlHelper htmlHelper, decimal amount)
        {
            var currencyService = htmlHelper.ViewContext.HttpContext.RequestServices
                .GetService<ICurrencyService>();
            
            if (currencyService == null)
                return amount.ToString("C");

            var currency = currencyService.GetCurrentTenantCurrencyAsync().GetAwaiter().GetResult();
            return currencyService.FormatCurrency(amount, currency);
        }

        public static string FormatCurrency(this IHtmlHelper htmlHelper, object amount)
        {
            if (amount == null) return "$0.00";
            
            if (decimal.TryParse(amount.ToString(), out decimal decimalAmount))
            {
                return FormatCurrency(htmlHelper, decimalAmount);
            }
            
            return amount.ToString() ?? "$0.00";
        }

        public static string GetCurrencySymbol(this IHtmlHelper htmlHelper)
        {
            var currencyService = htmlHelper.ViewContext.HttpContext.RequestServices
                .GetService<ICurrencyService>();
            
            if (currencyService == null)
                return "$";

            var currency = currencyService.GetCurrentTenantCurrencyAsync().GetAwaiter().GetResult();
            return currencyService.GetCurrencySymbol(currency);
        }
    }
}