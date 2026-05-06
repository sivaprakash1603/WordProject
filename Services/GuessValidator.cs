using System;
using WordProject.Exceptions;

namespace WordProject.Services
{
    internal class GuessValidator
    {
        public string Validate(string? guess)
        {
            if (string.IsNullOrWhiteSpace(guess))
            {
                throw new EmptyInputException();
            }

            string trimmedGuess = guess.Trim();

            if (trimmedGuess.Length < 5)
            {
                throw new InputLessThanFiveLettersException();
            }

            if (trimmedGuess.Length > 5)
            {
                throw new InputGreaterThanFiveLettersException();
            }

            foreach (char character in trimmedGuess)
            {
                if (char.IsDigit(character))
                {
                    throw new InputContainsNumbersException();
                }

                if (!char.IsLetter(character))
                {
                    throw new InputContainsSpecialCharactersException();
                }
            }

            return trimmedGuess.ToUpperInvariant();
        }
    }
}