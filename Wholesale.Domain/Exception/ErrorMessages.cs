namespace Wholesale.Domain.Exception
{
    public static class ErrorMessages
    {
        private static readonly Dictionary<ErrorCode, string> _messages = new()
        {

        };
        public static string GetMessage(ErrorCode errorCode)
        {
            return _messages.GetValueOrDefault(errorCode, "Unknown error occurred");
        }
    }
}
