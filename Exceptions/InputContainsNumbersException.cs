namespace WordProject.Exceptions
{
    internal class InputContainsNumbersException : InvalidGuessException
    {
        public InputContainsNumbersException() : base("Input cannot contain numbers.")
        {
        }
    }
}