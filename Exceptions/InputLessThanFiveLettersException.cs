namespace WordProject.Exceptions
{
    internal class InputLessThanFiveLettersException : InvalidGuessException
    {
        public InputLessThanFiveLettersException() : base("Input must be exactly 5 letters long.")
        {
        }
    }
}