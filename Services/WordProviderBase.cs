using WordProject.Data;
using WordProject.Enums;
using WordProject.Models;
using WordProject.Repositories;

namespace WordProject.Services
{
    internal abstract class WordProviderBase
    {
        protected readonly WordRepository WordRepository;

        protected WordProviderBase(DatabaseConnection dbConnection)
        {
            WordRepository = new WordRepository(dbConnection);
        }

        public abstract Word? GetRandomWord(Difficulty difficulty);

        protected Word? SelectRandomWord(string difficulty)
        {
            return WordRepository.GetRandomWord(difficulty);
        }
    }
}
