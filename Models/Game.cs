using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WordProject.Models
{
    internal partial class Game
    {
        public int Id { get; set; }
        public Word? CurrentWord { get; set; }
        public int Attempts { get; private set; }
        public int MaxAttempts { get; } = 6;
        public int Score { get; private set; }
        public List<string> PreviousGuesses { get; } = new List<string>();

        public Game(int id, Word? currentWord)
        {
            Id = id;
            CurrentWord = currentWord;
            Attempts = 0;
            Score = 0;
        }
    }
}