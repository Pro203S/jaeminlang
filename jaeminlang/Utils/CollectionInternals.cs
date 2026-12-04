namespace jaeminlang.Utils
{
    internal static class CollectionInternals
    {
        internal static object?[] GetArrayValue(object? raw, string message)
        {
            return raw switch
            {
                object?[] array => array,
                double[] numbers => [.. numbers.Cast<object?>()],
                _ => throw new InvalidCastException(message)
            };
        }

        internal static Dictionary<string, object?> GetDictionaryValue(object? raw, string message)
        {
            return raw as Dictionary<string, object?> ?? throw new InvalidCastException(message);
        }

        internal static object? GetCollectionElement(object? collection, string member)
        {
            if (collection is Dictionary<string, object?> dictionary)
            {
                string key = ResolveDictionaryKey(member);
                if (!dictionary.TryGetValue(key, out object? value))
                    throw new KeyNotFoundException(key + " 키가 딕셔너리에 없다");

                return value;
            }

            object?[] array = GetArrayValue(collection, "엄 이거 배열 딕셔너리 둘 다 아닌데?");
            return GetArrayElement(array, ArrayUtils.ResolveArrayIndex(member));
        }

        internal static void SetCollectionElement(object? collection, string member, object? value)
        {
            if (collection is Dictionary<string, object?> dictionary)
            {
                dictionary[ResolveDictionaryKey(member)] = value;
                return;
            }

            object?[] array = GetArrayValue(collection, "엄 이거 배열 딕셔너리 둘 다 아닌데?");
            int index = ArrayUtils.ResolveArrayIndex(member);
            EnsureArrayIndex(array, index);
            array[index] = value;
        }

        internal static string ResolveDictionaryKey(string token)
        {
            string key = TypeUtils.IsStringLiteral(token) ? token[1..^1] : token;
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("딕셔너리 키가 비었노루");

            return key;
        }

        internal static object? GetArrayElement(object?[] array, int index)
        {
            EnsureArrayIndex(array, index);
            return array[index];
        }

        internal static void EnsureArrayIndex(object?[] array, int index)
        {
            if (index < 0 || index >= array.Length)
                throw new IndexOutOfRangeException("야 이거 배열 벗어났다;;");
        }
    }
}
