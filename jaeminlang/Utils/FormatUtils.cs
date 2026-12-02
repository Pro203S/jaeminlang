using System.Globalization;

namespace jaeminlang.Utils
{
    public static class FormatUtils
    {
        public static string FormatOutputValue(object? value)
        {
            return value switch
            {
                null => "여친",
                string s => s,
                double d => d.ToString("0.###############################", CultureInfo.InvariantCulture),
                float f => f.ToString("0.###############################", CultureInfo.InvariantCulture),
                object?[] array => "[" + string.Join(", ", array.Select(FormatOutputValue)) + "]",
                double[] numbers => "[" + string.Join(", ", numbers.Select(number => FormatOutputValue(number))) + "]",
                Dictionary<string, object?> dictionary => "{" + string.Join(", ", dictionary.Select(entry => $"{entry.Key}: {FormatOutputValue(entry.Value)}")) + "}",
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString() ?? "여친"
            };
        }

        public static double ConvertToNumber(object? value, string message)
        {
            if (value is double number)
                return number;

            if (value == null)
                throw new InvalidCastException(message);

            if (value is string s)
            {
                if (TypeUtils.TryParseNumberLiteral(s, out double parsed, NumberStyles.Float | NumberStyles.AllowThousands))
                    return parsed;
                throw new InvalidCastException(message);
            }

            if (value is IConvertible convertible)
            {
                try
                {
                    return Convert.ToDouble(convertible, CultureInfo.InvariantCulture);
                }
                catch
                {
                }
            }

            throw new InvalidCastException(message);
        }
    }
}
