namespace Emberek_Project.Data
{
    [Serializable]
    internal class ABKivetel : Exception
    {
        public ABKivetel()
        {
        }

        public ABKivetel(string? message) : base(message)
        {
        }

        public ABKivetel(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}