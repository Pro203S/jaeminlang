using System.Text;

namespace jaeminlang.Utils
{
    public static class ConsoleUtils
    {
        private static readonly StreamWriter StandardOutput = new(Console.OpenStandardOutput(), new UTF8Encoding(false), 1024, true) { AutoFlush = true };
        private static readonly StreamWriter StandardError = new(Console.OpenStandardError(), new UTF8Encoding(false), 1024, true) { AutoFlush = true };

        internal static void WriteOutput(string value)
        {
            StandardOutput.Write(value);
        }

        public static void HandleError(string message)
        {
            StandardError.WriteLine(message);
        }

        public static void HandleError(Exception exception)
        {
            JMLException.FromException(exception).logError();
        }
    }
}
