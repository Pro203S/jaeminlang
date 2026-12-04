namespace jaeminlang
{
    public sealed class Function
    {
        public required JMLParser owner;
        public required int bodyStart;
        public required int returnLine;
        public required string[] parameters;
    }

    public static class Functions
    {
        private static readonly Dictionary<string, Function> functions = [];

        public static void Reset()
        {
            functions.Clear();
            functions.TrimExcess();
        }

        public static bool Contains(string key)
        {
            return functions.ContainsKey(key);
        }

        public static void SetValue(string key, Function func)
        {
            functions[key] = func;
        }

        public static Function? GetValue(string key)
        {
            return functions.TryGetValue(key, out Function? function) ? function : null;
        }

        public static Function GetRequired(string key)
        {
            return GetValue(key) ?? throw new ArgumentNullException(paramName: null, message: key + "는 없는 함수다;;");
        }
    }
}
