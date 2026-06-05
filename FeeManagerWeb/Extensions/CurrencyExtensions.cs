using FeeManagerWeb.Services;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FeeManagerWeb.Extensions
{
    public static class CurrencyExtensions
    {
        public static IHtmlContent Currency(this IHtmlHelper htmlHelper, decimal amount, string? currencyCode = null)
        {
            var currencyService = htmlHelper.ViewContext.HttpContext.RequestServices
                .GetService<ICurrencyService>();
            
            if (currencyService == null)
            {
                return new HtmlString($"${amount:N2}"); // Fallback
            }

            var formattedAmount = currencyService.FormatCurrency(amount, currencyCode);
            return new HtmlString(formattedAmount);
        }

        public static string CurrencySymbol(this IHtmlHelper htmlHelper, string? currencyCode = null)
        {
            var currencyService = htmlHelper.ViewContext.HttpContext.RequestServices
                .GetService<ICurrencyService>();
            
            return currencyService?.GetCurrencySymbol(currencyCode) ?? "$";
        }

        // ViewContext extensions for async operations
        public static async Task<string> GetCurrencySymbolAsync(this ViewContext viewContext, string? currencyCode = null)
        {
            var currencyService = viewContext.HttpContext.RequestServices
                .GetService<ICurrencyService>();
            
            if (currencyService == null) return "$";
            
            return await Task.FromResult(currencyService.GetCurrencySymbol(currencyCode));
        }

        public static async Task<string> FormatCurrencyAsync(this ViewContext viewContext, decimal amount, bool showDecimals = true, string? currencyCode = null)
        {
            var currencyService = viewContext.HttpContext.RequestServices
                .GetService<ICurrencyService>();
            
            if (currencyService == null) 
            {
                return showDecimals ? $"${amount:N2}" : $"${amount:N0}";
            }
            
            var symbol = currencyService.GetCurrencySymbol(currencyCode);
            var format = showDecimals ? "N2" : "N0";
            return await Task.FromResult($"{symbol}{amount.ToString(format)}");
        }
    }
}