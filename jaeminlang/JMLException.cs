using jaeminlang.Utils;

namespace jaeminlang
{
    public sealed class JMLException : Exception
    {
        public JMLException(string message, string? fileName, int? line) : this(message, fileName, line, null)
        {
        }

        private JMLException(string message, string? fileName, int? line, Exception? innerException) : base(message, innerException)
        {
            FileName = fileName;
            Line = line;
        }

        public string? FileName { get; }
        public int? Line { get; }
        internal bool IsFatal { get; init; }

        public void logError()
        {
            ConsoleUtils.HandleError(FileName != null && Line.HasValue ? $"{FileName}:{Line} {Message}" : Message);
        }

        internal static JMLException FromException(Exception exception, string? fileName = null, int? line = null)
        {
            if (exception is JMLException error && (error.Line.HasValue || !line.HasValue))
                return error;

            return new JMLException(exception.Message, fileName, line, exception) { IsFatal = exception is JMLException { IsFatal: true } };
        }
    }
}
