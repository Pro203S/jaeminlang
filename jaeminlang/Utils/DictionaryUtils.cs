namespace jaeminlang.Utils
{
    public static class DictionaryUtils
    {
        public static Dictionary<string, object?> GetDictionaryValue(string key)
        {
            object? raw = Variables.GetValue(key) ?? throw new ArgumentNullException(key + "이(가) 정의가 안됐잖아;;");
            return CollectionInternals.GetDictionaryValue(raw, key + "은(는) 딕셔너리가 아니잖아;;");
        }

        public static void SetDictionaryValue(string key, string[] rawEntries)
        {
            SetDictionaryValue(key, rawEntries.AsSpan());
        }

        public static void SetDictionaryValue(string key, ReadOnlySpan<string> rawEntries)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("딕셔너리 이름이 비었잖아;;");

            if (rawEntries.Length % 2 != 0)
                throw new ArgumentException("딕셔너리는 키와 값을 짝으로 줘야지;;");

            Dictionary<string, object?> dictionary = new(rawEntries.Length / 2);
            for (int i = 0; i < rawEntries.Length; i += 2)
            {
                string dictionaryKey = CollectionInternals.ResolveDictionaryKey(rawEntries[i]);
                dictionary[dictionaryKey] = VariableUtils.ResolveAssignableValue(rawEntries[i + 1]);
            }

            Variables.SetValue(key, dictionary);
        }
    }
}
