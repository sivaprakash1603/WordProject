using System;

namespace WordProject.Services
{
    internal class FeedbackGenerator
    {
        public char[] GenerateFeedback(string secretWord, string guess)
        {
            string secret = secretWord.ToUpperInvariant();
            string attempt = guess.ToUpperInvariant();
            char[] feedback = new char[secret.Length];
            int[] counts = new int[26];

            for (int index = 0; index < feedback.Length; index++)
            {
                feedback[index] = 'X';
            }

            // First pass: mark exact matches and count only unmatched secret letters.
            for (int index = 0; index < secret.Length; index++)
            {
                if (attempt[index] == secret[index])
                {
                    feedback[index] = 'G';
                }
                else
                {
                    counts[secret[index] - 'A']++;
                }
            }

            // Second pass: for non-green letters, assign Y only while unmatched counts remain.
            for (int index = 0; index < attempt.Length; index++)
            {
                if (feedback[index] == 'G')
                {
                    continue;
                }

                int letterIndex = attempt[index] - 'A';
                if (counts[letterIndex] > 0)
                {
                    feedback[index] = 'Y';
                    counts[letterIndex]--;
                }
            }

            return feedback;
        }
    }
}