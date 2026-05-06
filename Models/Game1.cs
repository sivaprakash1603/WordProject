using System;

namespace WordProject.Models
{
    internal partial class Game
    {
        public void RegisterGuess(string guess)
        {
            Attempts++;
            PreviousGuesses.Add(guess.ToUpperInvariant());
        }

        public bool HasAlreadyGuessed(string guess)
        {
            return PreviousGuesses.Contains(guess.ToUpperInvariant());
        }

        public void CalculateScore()
        {
            Score = Math.Max(0, 100 - ((Attempts - 1) * 15));
        }
    }
}