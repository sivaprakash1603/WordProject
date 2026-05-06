using System;
using WordProject.Enums;
using WordProject.Exceptions;
using WordProject.Interfaces;
using WordProject.Models;

namespace WordProject.Services
{
    internal class GameService : IGameInteract
    {
        private readonly WordProvider _wordProvider;
        private readonly GuessValidator _guessValidator;
        private readonly FeedbackGenerator _feedbackGenerator;
        private Game? _currentGame;

        public GameService()
        {
            _wordProvider = new WordProvider();
            _guessValidator = new GuessValidator();
            _feedbackGenerator = new FeedbackGenerator();
        }

        public void StartGame()
        {
            bool playAgain;

            DisplayRules();

            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Welcome to the Word Guessing Game!");
                Console.ResetColor();

                Difficulty difficulty = PromptDifficulty();
                Word? word = _wordProvider.GetRandomWord(difficulty);

                if (word == null)
                {
                    DisplayMessage("No words available for the selected difficulty.");
                    return;
                }

                _currentGame = new Game(1, word);
                PlayCurrentRound();
                playAgain = PromptReplay();
            } while (playAgain);

            EndGame();
        }

        private void DisplayRules()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Game Rules:");
            Console.WriteLine("G = Correct letter in correct position");
            Console.WriteLine("Y = Correct letter in wrong position");
            Console.WriteLine("X = Letter not present in the word");
            Console.WriteLine();
            Console.ResetColor();
        }

        private Difficulty PromptDifficulty()
        {
            while (true)
            {
                DisplayMessage("Select difficulty level (Easy, Medium, Difficult): ");
                string input = Console.ReadLine() ?? string.Empty;

                try
                {
                    if (!Enum.TryParse(input, true, out Difficulty difficulty))
                    {
                        throw new InvalidDifficultyException(input);
                    }

                    return difficulty;
                }
                catch (InvalidDifficultyException ex)
                {
                    DisplayMessage($"Error: {ex.Message}");
                }
            }
        }

        private void PlayCurrentRound()
        {
            if (_currentGame?.CurrentWord == null)
            {
                return;
            }

            string secretWord = _currentGame.CurrentWord.Text.ToUpperInvariant();

            DisplayMessage($"Game started! Your word has {secretWord.Length} letters.");
            DisplayClue(_currentGame.CurrentWord.Clue);

            while (_currentGame.Attempts < _currentGame.MaxAttempts)
            {
                string guess;

                try
                {
                    guess = _guessValidator.Validate(GetUserInput());
                }
                catch (InvalidGuessException ex)
                {
                    DisplayMessage($"Error: {ex.Message}");
                    continue;
                }

                if (_currentGame.HasAlreadyGuessed(guess))
                {
                    DisplayMessage("You already tried that word. Please enter a different guess.");
                    continue;
                }

                _currentGame.RegisterGuess(guess);
                char[] feedback = _feedbackGenerator.GenerateFeedback(secretWord, guess);

                DisplayGuessWithFeedback(guess, feedback);

                if (guess == secretWord)
                {
                    DisplayMessage(GetAttemptComment(_currentGame.Attempts));
                    _currentGame.CalculateScore();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"You guessed it! Score: {_currentGame.Score}");
                    Console.ResetColor();
                    return;
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Out of attempts. The word was {secretWord}.");
            Console.ResetColor();
        }

        private bool PromptReplay()
        {
            while (true)
            {
                DisplayMessage("Play again? (Y/N): ");
                string input = (Console.ReadLine() ?? string.Empty).Trim();

                if (input.Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (input.Equals("N", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                DisplayMessage("Please enter Y or N.");
            }
        }

        public void EndGame()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Game ended. Thanks for playing!");
            Console.ResetColor();
            _currentGame = null;
        }

        public void DisplayClue(string clue)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"Clue: {clue}");
            Console.ResetColor();
        }

        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void DisplayWord(string word)
        {
            Console.WriteLine($"The word was: {word}");
        }

        public string GetUserInput()
        {
            Console.Write("Enter your guess: ");
            return Console.ReadLine() ?? string.Empty;
        }

        private void DisplayGuessWithFeedback(string guess, char[] feedback)
        {
            Console.WriteLine(string.Join(" ", guess.ToUpperInvariant().ToCharArray()));

            ConsoleColor originalColor = Console.ForegroundColor;

            foreach (char marker in feedback)
            {
                Console.ForegroundColor = marker switch
                {
                    'G' => ConsoleColor.Green,
                    'Y' => ConsoleColor.Yellow,
                    _ => ConsoleColor.DarkGray
                };

                Console.Write($"{marker} ");
            }

            Console.ForegroundColor = originalColor;
            Console.WriteLine();
        }

        private static string GetAttemptComment(int attempt)
        {
            return attempt switch
            {
                1 => "Genius!",
                2 => "Excellent!",
                3 => "Great job!",
                4 => "Good work!",
                5 => "Nice try!",
                6 => "That was close!",
                _ => string.Empty
            };
        }
    }
}