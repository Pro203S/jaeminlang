namespace jaeminlang.Utils
{
    public static class VariableUtils
    {
        public static string GetStringValue(string key)
        {
            object? raw = Variables.GetValue(key);

            if (raw == null)
                throw new NullReferenceException(key + " 변수에 값이 없노");

            return raw switch
            {
                string s => s,
                _ => FormatUtils.FormatOutputValue(raw)
            };
        }

        public static double GetNumberValue(string key)
        {
            object? raw = Variables.GetValue(key);

            if (raw is double number)
                return number;

            if (raw == null)
                throw new ArgumentNullException(paramName: null, message: key + "는 무슨 변수인지 모르겠노");

            return FormatUtils.ConvertToNumber(raw, "엄 숫자가 아니노!! 줴줴이야");
        }

        public static object? ResolveAssignableValue(string token)
        {
            if (token == "여친")
                return null;

            if (TypeUtils.IsStringLiteral(token))
                return token[1..^1];

            if (TypeUtils.TryParseNumberLiteral(token, out double number))
                return number;

            if (token.Contains('.'))
                return CollectionUtils.ResolveCollectionItemValue(token);

            if (!Variables.TryGetValue(token, out object? value))
                throw new ArgumentNullException(paramName: null, message: "없는 변수 썼음 ㅁㅌㅊ?");

            return value;
        }

        public static string ResolveOutput(string token)
        {
            return FormatUtils.FormatOutputValue(ResolveOptionalValue(token));
        }

        public static object? ResolveOptionalValue(string token)
        {
            if (token == "여친")
                return null;

            if (TypeUtils.IsStringLiteral(token))
                return token[1..^1];

            if (TypeUtils.TryParseNumberLiteral(token, out double number))
                return number;

            if (token.Contains('.'))
                return CollectionUtils.ResolveCollectionItemValue(token);

            return Variables.GetValue(token);
        }

        public static double ResolveNumberValue(string token)
        {
            if (TypeUtils.TryParseNumberLiteral(token, out double number))
                return number;

            if (token.Contains('.'))
                return FormatUtils.ConvertToNumber(CollectionUtils.ResolveCollectionItemValue(token), token + "은(는) 숫자가 아니다;;");

            return GetNumberValue(token);
        }

        public static object? ResolveSingleValue(string[] tokens, Func<string, bool>? functionExists, Func<string, string[], object?[]>? invokeFunction) => ResolveSingleValue(tokens.AsSpan(), functionExists, invokeFunction);

        public static object? ResolveSingleValue(ReadOnlySpan<string> tokens, Func<string, bool>? functionExists, Func<string, string[], object?[]>? invokeFunction)
        {
            if (LooksLikeFunctionCall(tokens, functionExists))
            {
                object?[] returned = InvokeFunctionTokens(tokens, invokeFunction);
                if (returned.Length != 1)
                    throw new ArgumentException("값은 하나여야한다;;");

                return returned[0];
            }

            if (tokens.Length != 1)
                throw new ArgumentException("값은 하나여야한다;;");

            return ResolveAssignableValue(tokens[0]);
        }

        public static object?[] ResolveOutputValues(string[] tokens, Func<string, bool>? functionExists, Func<string, string[], object?[]>? invokeFunction) => ResolveOutputValues(tokens.AsSpan(), functionExists, invokeFunction);

        public static object?[] ResolveOutputValues(ReadOnlySpan<string> tokens, Func<string, bool>? functionExists, Func<string, string[], object?[]>? invokeFunction)
        {
            if (LooksLikeFunctionCall(tokens, functionExists))
                return InvokeFunctionTokens(tokens, invokeFunction);

            object?[] values = new object?[tokens.Length];
            for (int i = 0; i < tokens.Length; i++)
                values[i] = ResolveOptionalValue(tokens[i]);
            return values;
        }

        public static object?[] ResolveReturnValues(string[] tokens, Func<string, bool>? functionExists, Func<string, string[], object?[]>? invokeFunction) => ResolveReturnValues(tokens.AsSpan(), functionExists, invokeFunction);

        public static object?[] ResolveReturnValues(ReadOnlySpan<string> tokens, Func<string, bool>? functionExists, Func<string, string[], object?[]>? invokeFunction)
        {
            if (tokens.Length == 0)
                return [];

            if (LooksLikeFunctionCall(tokens, functionExists))
                return InvokeFunctionTokens(tokens, invokeFunction);

            object?[] values = new object?[tokens.Length];
            for (int i = 0; i < tokens.Length; i++)
                values[i] = ResolveAssignableValue(tokens[i]);
            return values;
        }

        public static bool LooksLikeFunctionCall(string[] tokens, Func<string, bool>? functionExists)
        {
            return LooksLikeFunctionCall(tokens.AsSpan(), functionExists);
        }

        public static bool LooksLikeFunctionCall(ReadOnlySpan<string> tokens, Func<string, bool>? functionExists)
        {
            if (tokens.Length == 0 || functionExists == null)
                return false;

            if (!functionExists(tokens[0]))
                return false;

            return tokens.Length > 1 || !Variables.ContainsKey(tokens[0]);
        }

        public static object?[] InvokeFunctionTokens(string[] tokens, Func<string, string[], object?[]>? invokeFunction) => InvokeFunctionTokens(tokens.AsSpan(), invokeFunction);

        public static object?[] InvokeFunctionTokens(ReadOnlySpan<string> tokens, Func<string, string[], object?[]>? invokeFunction)
        {
            if (invokeFunction == null)
                throw new InvalidOperationException("함수를 실행할수가 없다;; 어카냐");

            return invokeFunction(tokens[0], tokens[1..].ToArray());
        }
    }
}
