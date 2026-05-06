using WordProject.Enums;
using WordProject.Models;

namespace WordProject.Services
{
    internal class WordProvider : WordProviderBase
    {
        public override Word? GetRandomWord(Difficulty difficulty)
        {
            return SelectRandomWord(difficulty.ToString());
        }
    }
}