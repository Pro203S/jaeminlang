using System.Globalization;

namespace jaeminlang.Utils
{
    public static class TypeUtils
    {
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
        internal const double NumericEpsilon = 1e-10;

        public static bool IsNumber(object n)
        {
            string? str = Convert.ToString(n, Culture);
            if (str == null)
                return false;

            return TryParseNumberLiteral(str, out _);
        }

        internal static bool TryParseNumberLiteral(string token, out double number, NumberStyles styles = NumberStyles.Float)
        {
            ReadOnlySpan<char> name = token.AsSpan().Trim();
            if (!name.IsEmpty && name[0] is '+' or '-')
                name = name[1..];

            if (name.Equals("NaN", StringComparison.OrdinalIgnoreCase) || name.Equals("Infinity", StringComparison.OrdinalIgnoreCase))
            {
                number = default;
                return false;
            }

            return double.TryParse(token, styles, Culture, out number);
        }

        internal static bool NumbersEqual(double left, double right)
        {
            return left == right || Math.Abs(left - right) <= NumericEpsilon;
        }

        internal static bool TryConvertToInt32(double number, out int integer)
        {
            if (number >= int.MinValue && number <= int.MaxValue && number == Math.Truncate(number))
            {
                integer = (int)number;
                return true;
            }

            integer = default;
            return false;
        }

        public static bool IsExpression(string n)
        {
            return !string.IsNullOrEmpty(n) && (n[0] is '+' or '-' or '/' or '*' or '^' || IsNumericPrefix(n[0]));
        }

        internal static bool HasNumericPrefix(string token)
        {
            return token.Length > 0 && IsNumericPrefix(token[0]);
        }

        internal static bool IsNumericPrefix(char prefix)
        {
            return prefix is '$' or '~';
        }

        public static bool IsStringLiteral(string token)
        {
            return token.StartsWith('\"') && token.EndsWith('\"');
        }
    }
}
