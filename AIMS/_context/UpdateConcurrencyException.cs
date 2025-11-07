
namespace _context
{
    [Serializable]
    internal class UpdateConcurrencyException : Exception
    {
        public UpdateConcurrencyException()
        {
        }

        public UpdateConcurrencyException(string message) : base(message)
        {
        }

        public UpdateConcurrencyException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}