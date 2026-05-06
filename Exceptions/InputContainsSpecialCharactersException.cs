namespace WordProject.Exceptions
{
    internal class InputContainsSpecialCharactersException : InvalidGuessException
    {
        public InputContainsSpecialCharactersException() : base("Input can contain letters only.")
        {
        }
    }
}