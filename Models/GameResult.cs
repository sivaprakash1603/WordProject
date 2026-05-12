using System;

namespace WordProject.Models
{
    public class GameResult
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int WordId { get; set; }
        public string Word { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public int AttemptsUsed { get; set; }
        public int Score { get; set; }
        public bool Won { get; set; }
        public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

        public GameResult() { }

        public GameResult(int userId, int wordId, string word, string difficulty, int attemptsUsed, int score, bool won)
        {
            UserId = userId;
            WordId = wordId;
            Word = word;
            Difficulty = difficulty;
            AttemptsUsed = attemptsUsed;
            Score = score;
            Won = won;
            PlayedAt = DateTime.UtcNow;
        }
    }
}
