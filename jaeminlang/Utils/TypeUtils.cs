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

        public static bool IsExpression(string n)
        {
            return !string.IsNullOrEmpty(n) && n[0] is '+' or '-' or '/' or '*' or '^' or '$' or '~';
        }

        public static bool IsStringLiteral(string token)
        {
            return token.StartsWith('\"') && token.EndsWith('\"');
        }
    }
}
