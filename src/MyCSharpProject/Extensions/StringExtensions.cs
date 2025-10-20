using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace MyCSharpProject.Extensions
{
    /// <summary>
    /// Extension methods for string operations
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Checks if the string is null or empty
        /// </summary>
        /// <param name="value">The string to check</param>
        /// <returns>True if null or empty, false otherwise</returns>
        public static bool IsNullOrEmpty(this string? value)
        {
            return string.IsNullOrEmpty(value);
        }

        /// <summary>
        /// Checks if the string is null, empty, or whitespace
        /// </summary>
        /// <param name="value">The string to check</param>
        /// <returns>True if null, empty, or whitespace, false otherwise</returns>
        public static bool IsNullOrWhiteSpace(this string? value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Truncates the string to the specified length
        /// </summary>
        /// <param name="value">The string to truncate</param>
        /// <param name="maxLength">Maximum length</param>
        /// <param name="suffix">Suffix to add if truncated (default: "...")</param>
        /// <returns>Truncated string</returns>
        public static string Truncate(this string value, int maxLength, string suffix = "...")
        {
            if (value == null)
                return string.Empty;

            if (value.Length <= maxLength)
                return value;

            return value.Substring(0, maxLength - suffix.Length) + suffix;
        }

        /// <summary>
        /// Converts the string to title case
        /// </summary>
        /// <param name="value">The string to convert</param>
        /// <returns>Title case string</returns>
        public static string ToTitleCase(this string value)
        {
            if (value.IsNullOrWhiteSpace())
                return value;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value.ToLower());
        }

        /// <summary>
        /// Removes all whitespace from the string
        /// </summary>
        /// <param name="value">The string to process</param>
        /// <returns>String without whitespace</returns>
        public static string RemoveWhitespace(this string value)
        {
            if (value.IsNullOrWhiteSpace())
                return value;

            return Regex.Replace(value, @"\s+", "");
        }

        /// <summary>
        /// Checks if the string is a valid email address
        /// </summary>
        /// <param name="value">The string to check</param>
        /// <returns>True if valid email, false otherwise</returns>
        public static bool IsValidEmail(this string value)
        {
            if (value.IsNullOrWhiteSpace())
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(value);
                return addr.Address == value;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the string is a valid phone number
        /// </summary>
        /// <param name="value">The string to check</param>
        /// <returns>True if valid phone number, false otherwise</returns>
        public static bool IsValidPhoneNumber(this string value)
        {
            if (value.IsNullOrWhiteSpace())
                return false;

            // Basic phone number validation - contains only digits, spaces, hyphens, and parentheses
            var cleanNumber = value.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            return cleanNumber.Length >= 10 && cleanNumber.All(char.IsDigit);
        }

        /// <summary>
        /// Converts the string to a slug (URL-friendly format)
        /// </summary>
        /// <param name="value">The string to convert</param>
        /// <returns>Slug string</returns>
        public static string ToSlug(this string value)
        {
            if (value.IsNullOrWhiteSpace())
                return string.Empty;

            // Remove accents and convert to lowercase
            var normalized = value.Normalize(NormalizationForm.FormD);
            var withoutAccents = new string(
                normalized.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray());

            // Replace spaces with hyphens and remove invalid characters
            var slug = Regex.Replace(withoutAccents.ToLowerInvariant(), @"[^a-z0-9\s-]", "")
                           .Replace(" ", "-")
                           .Replace("--", "-")
                           .Trim('-');

            return slug;
        }

        /// <summary>
        /// Masks sensitive information in the string
        /// </summary>
        /// <param name="value">The string to mask</param>
        /// <param name="maskChar">Character to use for masking (default: '*')</param>
        /// <param name="visibleChars">Number of characters to keep visible at the end (default: 4)</param>
        /// <returns>Masked string</returns>
        public static string MaskSensitive(this string value, char maskChar = '*', int visibleChars = 4)
        {
            if (value.IsNullOrWhiteSpace() || value.Length <= visibleChars)
                return value;

            var maskedLength = value.Length - visibleChars;
            var masked = new string(maskChar, maskedLength);
            return masked + value.Substring(maskedLength);
        }

        /// <summary>
        /// Checks if the string contains only digits
        /// </summary>
        /// <param name="value">The string to check</param>
        /// <returns>True if contains only digits, false otherwise</returns>
        public static bool IsNumeric(this string value)
        {
            if (value.IsNullOrWhiteSpace())
                return false;

            return value.All(char.IsDigit);
        }

        /// <summary>
        /// Converts the string to camelCase
        /// </summary>
        /// <param name="value">The string to convert</param>
        /// <returns>CamelCase string</returns>
        public static string ToCamelCase(this string value)
        {
            if (value.IsNullOrWhiteSpace())
                return value;

            var words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                return value;

            var result = words[0].ToLowerInvariant();
            for (int i = 1; i < words.Length; i++)
            {
                result += words[i].ToTitleCase().Replace(" ", "");
            }

            return result;
        }

        /// <summary>
        /// Converts the string to PascalCase
        /// </summary>
        /// <param name="value">The string to convert</param>
        /// <returns>PascalCase string</returns>
        public static string ToPascalCase(this string value)
        {
            if (value.IsNullOrWhiteSpace())
                return value;

            var camelCase = value.ToCamelCase();
            if (camelCase.Length == 0)
                return camelCase;

            return char.ToUpperInvariant(camelCase[0]) + camelCase.Substring(1);
        }
    }
}
