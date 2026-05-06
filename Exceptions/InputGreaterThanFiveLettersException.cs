namespace WordProject.Exceptions
{
    internal class InputGreaterThanFiveLettersException : InvalidGuessException
    {
        public InputGreaterThanFiveLettersException() : base("Input must be exactly 5 letters long.")
        {
        }
    }
}