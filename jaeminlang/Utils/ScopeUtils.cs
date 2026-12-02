namespace jaeminlang.Utils
{
    public static class ScopeUtils
    {
        public static Dictionary<string, object?>? FindScope(IReadOnlyList<Dictionary<string, object?>> scopes, string key)
        {
            if (scopes.Count == 0)
                return null;

            if (scopes[^1].ContainsKey(key))
                return scopes[^1];

            return scopes.Count > 1 && scopes[0].ContainsKey(key) ? scopes[0] : null;
        }
    }
}
