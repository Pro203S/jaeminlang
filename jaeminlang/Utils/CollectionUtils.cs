namespace jaeminlang.Utils
{
    public static class CollectionUtils
    {
        public static object? ResolveCollectionItemValue(string token)
        {
            (string collectionName, string[] members) = ParseCollectionAccess(token);
            if (!Variables.TryGetValue(collectionName, out object? current))
                throw new ArgumentNullException(paramName: null, message: collectionName + "이(가) 정의가 안됐노루;;");

            foreach (string member in members)
            {
                current = CollectionInternals.GetCollectionElement(current, member);
            }

            return current;
        }

        public static void SetCollectionItemValue(string token, object? value)
        {
            (string collectionName, string[] members) = ParseCollectionAccess(token);
            if (!Variables.TryGetValue(collectionName, out object? current))
                throw new ArgumentNullException(paramName: null, message: collectionName + "이(가) 정의가 안됐노루;;");

            for (int i = 0; i < members.Length - 1; i++)
            {
                current = CollectionInternals.GetCollectionElement(current, members[i]);
            }

            CollectionInternals.SetCollectionElement(current, members[^1], value);
        }

        public static (string collectionName, string[] members) ParseCollectionAccess(string token)
        {
            string[] parts = token.Split('.');
            if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[0]))
                throw new InvalidCastException("컬렉션 접근 잘못했다");

            return (parts[0], parts[1..]);
        }
    }
}
