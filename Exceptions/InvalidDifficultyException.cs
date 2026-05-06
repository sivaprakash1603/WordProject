using System;

namespace WordProject.Exceptions
{
    internal class InvalidDifficultyException : Exception
    {
        public InvalidDifficultyException()
            : base("Invalid difficulty level. Please choose Easy, Medium, or Difficult.")
        {
        }

        public InvalidDifficultyException(string difficulty)
            : base($"Invalid difficulty level: {difficulty}. Please choose Easy, Medium, or Difficult.")
        {
        }
    }
}