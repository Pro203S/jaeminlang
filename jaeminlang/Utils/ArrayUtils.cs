using System.Globalization;

namespace jaeminlang.Utils
{
    public static class ArrayUtils
    {
        public static object?[] GetArrayValue(string key)
        {
            object? raw = Variables.GetValue(key) ?? throw new ArgumentNullException(paramName: null, message: key + "가 정의가 안됐노루");
            return CollectionInternals.GetArrayValue(raw, key + "은(는) 배열이 아니노루");
        }

        public static void SetArrayValue(string key, string[] rawValues)
        {
            SetArrayValue(key, rawValues.AsSpan());
        }

        public static void SetArrayValue(string key, ReadOnlySpan<string> rawValues)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("배열 이름 비었노");

            object?[] values = new object?[rawValues.Length];
            for (int i = 0; i < rawValues.Length; i++)
                values[i] = VariableUtils.ResolveAssignableValue(rawValues[i]);
            Variables.SetValue(key, values);
        }

        public static void SetArrayItemValue(string rawKey, string rawValue)
        {
            SetArrayItemValue(rawKey, VariableUtils.ResolveAssignableValue(rawValue));
        }

        public static void SetArrayItemValue(string rawKey, object? rawValue)
        {
            (string arrayName, int[] indices) = ParseArrayAccess(rawKey);
            object?[] array = GetArrayValue(arrayName);

            for (int i = 0; i < indices.Length - 1; i++)
            {
                object? next = CollectionInternals.GetArrayElement(array, indices[i]);
                array = CollectionInternals.GetArrayValue(next, "다차원 배열이 아니노루");
            }

            int lastIndex = indices[^1];
            CollectionInternals.EnsureArrayIndex(array, lastIndex);
            array[lastIndex] = rawValue;
        }

        public static object? ResolveArrayItemValue(string token)
        {
            (string arrayName, int[] indices) = ParseArrayAccess(token);
            object? current = Variables.GetValue(arrayName) ?? throw new ArgumentNullException(paramName: null, message: "없는 변수 썼음 ㅁㅌㅊ?");

            foreach (int index in indices)
            {
                object?[] array = CollectionInternals.GetArrayValue(current, "배열 접근이 이야 그냥 이야..");
                current = CollectionInternals.GetArrayElement(array, index);
            }

            return current;
        }

        public static (string arrayName, int[] indices) ParseArrayAccess(string token)
        {
            string[] parts = token.Split('.');
            if (parts.Length < 2)
                throw new InvalidCastException("아 맞다 여기 숫자 적어야하지");

            List<int> indices = [];
            foreach (string part in parts.Skip(1))
            {
                indices.Add(ResolveArrayIndex(part));
            }

            return (parts[0], [.. indices]);
        }

        internal static int ResolveArrayIndex(string token)
        {
            if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int literalIndex))
                return literalIndex;

            string error = token + "는 배열 인덱스로 못쓰노루;;";
            double index;
            if (TypeUtils.HasNumericPrefix(token))
            {
                index = VariableUtils.ResolveNumberValue(token);
            }
            else
            {
                if (!Variables.TryGetValue(token, out object? rawIndex))
                    throw new ArgumentNullException(paramName: null, message: token + "이(가) 정의가 안됐노루;;");

                index = FormatUtils.ConvertToNumber(rawIndex, error);
            }

            if (!TypeUtils.TryConvertToInt32(index, out int integer))
                throw new InvalidCastException(error);

            return integer;
        }
    }
}
