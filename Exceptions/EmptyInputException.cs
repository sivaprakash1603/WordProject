namespace WordProject.Exceptions
{
    internal class EmptyInputException : InvalidGuessException
    {
        public EmptyInputException() : base("Input cannot be empty.")
        {
        }
    }
}