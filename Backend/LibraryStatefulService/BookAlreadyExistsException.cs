namespace LibraryStatefulService
{
    [Serializable]
    internal class BookAlreadyExistsException : Exception
    {
        public BookAlreadyExistsException()
        {
        }

        public BookAlreadyExistsException(string? message) : base(message)
        {
        }

        public BookAlreadyExistsException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}