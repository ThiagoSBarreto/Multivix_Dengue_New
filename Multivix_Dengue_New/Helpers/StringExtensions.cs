using System.Globalization;
using System.Text.RegularExpressions;

namespace Multivix_Dengue_New.Helpers
{
    public static class StringExtensions
    {
        public static string ToTitleCaseInvariant(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return str ?? string.Empty;
            }

            CultureInfo culture = CultureInfo.CurrentCulture;
            TextInfo textInfo = culture.TextInfo;

            string normalized = Regex.Replace(str.Trim(), @"\s+", " ");
            string lower = normalized.ToLower(culture);

            return textInfo.ToTitleCase(lower);
        }
    }
}
