namespace jaeminlang.Utils
{
    public static class DictionaryUtils
    {
        public static Dictionary<string, object?> GetDictionaryValue(string key)
        {
            object? raw = Variables.GetValue(key) ?? throw new ArgumentNullException(paramName: null, message: "없는 변수 썼음 ㅁㅌㅊ?");
            return CollectionInternals.GetDictionaryValue(raw, key + " << 이거 딕셔너리 아니다 ㅇㅇ");
        }

        public static void SetDictionaryValue(string key, string[] rawEntries)
        {
            SetDictionaryValue(key, rawEntries.AsSpan());
        }

        public static void SetDictionaryValue(string key, ReadOnlySpan<string> rawEntries)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("딕셔너리가 이름도 없노 ㅋㅋ");

            if (rawEntries.Length % 2 != 0)
                throw new ArgumentException("엄 키워드에 인수가 없노");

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
