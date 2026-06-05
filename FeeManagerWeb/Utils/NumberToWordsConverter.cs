using System;
using System.Globalization;

namespace FeeManagerWeb.Utils
{
    public static class NumberToWordsConverter
    {
        private static readonly string[] Ones = 
        {
            "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
            "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", 
            "seventeen", "eighteen", "nineteen"
        };

        private static readonly string[] Tens = 
        {
            "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
        };

        public static string ConvertToWords(decimal amount, string currency = "dollars")
        {
            if (amount == 0)
                return $"Zero {GetCurrencyWord(currency, false)}";

            if (amount < 0)
                return $"Negative {ConvertToWords(-amount, currency)}";

            var wholePart = (long)Math.Floor(amount);
            var decimalPart = (int)Math.Round((amount - wholePart) * 100);

            var result = ConvertWholeNumber(wholePart);
            result += " " + GetCurrencyWord(currency, wholePart != 1);

            if (decimalPart > 0)
            {
                var subunitWord = GetSubunitWord(currency, decimalPart != 1);
                result += $" and {ConvertWholeNumber(decimalPart)} {subunitWord}";
            }

            return CapitalizeFirstLetter(result);
        }

        private static string GetCurrencyWord(string currency, bool plural)
        {
            switch (currency.ToLower())
            {
                case "ghana cedis":
                case "gh₵":
                case "cedis":
                    return plural ? "Ghana Cedis" : "Ghana Cedi";
                case "dollars":
                case "usd":
                    return plural ? "dollars" : "dollar";
                default:
                    return currency;
            }
        }

        private static string GetSubunitWord(string currency, bool plural)
        {
            switch (currency.ToLower())
            {
                case "ghana cedis":
                case "gh₵":
                case "cedis":
                    return plural ? "pesewas" : "pesewa";
                case "dollars":
                case "usd":
                    return plural ? "cents" : "cent";
                default:
                    return plural ? "cents" : "cent";
            }
        }

        private static string ConvertWholeNumber(long number)
        {
            if (number == 0)
                return "";

            if (number < 20)
                return Ones[number];

            if (number < 100)
                return Tens[number / 10] + (number % 10 != 0 ? "-" + Ones[number % 10] : "");

            if (number < 1000)
            {
                var hundreds = number / 100;
                var remainder = number % 100;
                return Ones[hundreds] + " hundred" + (remainder != 0 ? " " + ConvertWholeNumber(remainder) : "");
            }

            if (number < 1000000)
            {
                var thousands = number / 1000;
                var remainder = number % 1000;
                return ConvertWholeNumber(thousands) + " thousand" + (remainder != 0 ? " " + ConvertWholeNumber(remainder) : "");
            }

            if (number < 1000000000)
            {
                var millions = number / 1000000;
                var remainder = number % 1000000;
                return ConvertWholeNumber(millions) + " million" + (remainder != 0 ? " " + ConvertWholeNumber(remainder) : "");
            }

            var billions = number / 1000000000;
            var billionRemainder = number % 1000000000;
            return ConvertWholeNumber(billions) + " billion" + (billionRemainder != 0 ? " " + ConvertWholeNumber(billionRemainder) : "");
        }

        private static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1);
        }
    }
}