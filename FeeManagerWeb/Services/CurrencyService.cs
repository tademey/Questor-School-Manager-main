using System.Globalization;
using FeeManagerInfrastructure.Tenancy;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerWeb.Services
{
    public interface ICurrencyService
    {
        string GetCurrencySymbol(string? currencyCode);
        string FormatCurrency(decimal amount, string? currencyCode);
        string GetCurrencyDisplayName(string? currencyCode);
        List<CurrencyOption> GetAvailableCurrencies();
        Task<string> GetCurrentTenantCurrencyAsync();
    }

    public class CurrencyService : ICurrencyService
    {
        private readonly ITenantContext _tenantContext;
        private readonly FeeManagerDbContext _context;
        private readonly Dictionary<string, CurrencyInfo> _currencies;

        public CurrencyService(ITenantContext tenantContext, FeeManagerDbContext context)
        {
            _tenantContext = tenantContext;
            _context = context;
            _currencies = InitializeCurrencies();
        }

        public string GetCurrencySymbol(string? currencyCode)
        {
            if (string.IsNullOrEmpty(currencyCode))
            {
                // For synchronous calls, use default if tenant context not available
                currencyCode = "USD";
            }

            return _currencies.TryGetValue(currencyCode.ToUpperInvariant(), out var currency) 
                ? currency.Symbol 
                : "$"; // Default fallback
        }

        public async Task<string> GetCurrentTenantCurrencyAsync()
        {
            if (_tenantContext.CurrentTenantId.HasValue)
            {
                var tenant = await _context.Tenants
                    .FirstOrDefaultAsync(t => t.Id == _tenantContext.CurrentTenantId.Value);
                return tenant?.Currency ?? "USD";
            }
            return "USD";
        }

        public string FormatCurrency(decimal amount, string? currencyCode)
        {
            var symbol = GetCurrencySymbol(currencyCode);
            return $"{symbol}{amount:N2}";
        }

        public async Task<string> FormatCurrencyAsync(decimal amount, string? currencyCode = null)
        {
            if (string.IsNullOrEmpty(currencyCode))
            {
                currencyCode = await GetCurrentTenantCurrencyAsync();
            }
            
            var symbol = GetCurrencySymbol(currencyCode);
            return $"{symbol}{amount:N2}";
        }

        public string GetCurrencyDisplayName(string? currencyCode)
        {
            if (string.IsNullOrEmpty(currencyCode))
                return "US Dollar";

            return _currencies.TryGetValue(currencyCode.ToUpperInvariant(), out var currency) 
                ? currency.DisplayName 
                : "US Dollar";
        }

        public List<CurrencyOption> GetAvailableCurrencies()
        {
            // Return currencies in specific order: Ghana Cedis first, then US Dollar, then Naira
            return new List<CurrencyOption>
            {
                new CurrencyOption { Code = "GHS", DisplayName = "Ghana Cedi", Symbol = "GH₵" },
                new CurrencyOption { Code = "USD", DisplayName = "US Dollar", Symbol = "$" },
                new CurrencyOption { Code = "NGN", DisplayName = "Nigerian Naira", Symbol = "₦" }
            };
        }

        private Dictionary<string, CurrencyInfo> InitializeCurrencies()
        {
            return new Dictionary<string, CurrencyInfo>
            {
                { "GHS", new CurrencyInfo("GHS", "Ghana Cedi", "GH₵") },
                { "USD", new CurrencyInfo("USD", "US Dollar", "$") },
                { "NGN", new CurrencyInfo("NGN", "Nigerian Naira", "₦") }
            };
        }
    }

    public class CurrencyInfo
    {
        public CurrencyInfo(string code, string displayName, string symbol)
        {
            Code = code;
            DisplayName = displayName;
            Symbol = symbol;
        }

        public string Code { get; }
        public string DisplayName { get; }
        public string Symbol { get; }
    }

    public class CurrencyOption
    {
        public string Code { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
    }
}