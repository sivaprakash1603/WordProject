using WordProject.Data;
using WordProject.Enums;
using WordProject.Models;

namespace WordProject.Services
{
    internal class WordProvider : WordProviderBase
    {
        public WordProvider(DatabaseConnection dbConnection) : base(dbConnection)
        {
        }

        public override Word? GetRandomWord(Difficulty difficulty)
        {
            return SelectRandomWord(difficulty.ToString());
        }
    }
}
