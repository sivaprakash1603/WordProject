using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WordProject.Models;

namespace WordProject.Repositories
{
    internal class WordRepository : RepositoryBase<Word, int>
    {
        public WordRepository()
            : base(new List<Word>
            {
                // Easy (5)
                new Word(1, "Apple", "A sweet, crisp fruit commonly eaten fresh.", "Easy"),
                new Word(2, "Table", "A piece of furniture with a flat top and legs.", "Easy"),
                new Word(3, "River", "A large natural stream of water flowing to the sea.", "Easy"),
                new Word(4, "Cloud", "A visible mass of condensed water vapor in the sky.", "Easy"),
                new Word(5, "Bread", "A staple food made from flour, water, and yeast.", "Easy"),

                // Medium (5)
                new Word(6, "Light", "Visible radiant energy that makes sight possible.", "Medium"),
                new Word(7, "Phone", "A device used for voice or data communication.", "Medium"),
                new Word(8, "Stone", "A small piece of rock or a unit of building material.", "Medium"),
                new Word(9, "Piano", "A large musical keyboard instrument.", "Medium"),
                new Word(10, "Metal", "A solid material that is typically hard and shiny.", "Medium"),

                // Difficult (5)
                new Word(11, "Fjord", "A narrow inlet of the sea between steep cliffs.", "Difficult"),
                new Word(12, "Crypt", "An underground room or vault beneath a church.", "Difficult"),
                new Word(13, "Nymph", "A mythological spirit of nature often in the form of a young woman.", "Difficult"),
                new Word(14, "Glyph", "A symbolic figure or character carved or inscribed.", "Difficult"),
                new Word(15, "Joust", "To engage in combat on horseback with lances.", "Difficult")
            })
        {
        }

        public List<Word> GetAllWords()
        {
            return GetAll();
        }

        public override Word? GetById(int id)
        {
            foreach (Word word in Items)
            {
                if (word.Id == id)
                {
                    return word;
                }
            }

            return null;
        }

        public override bool Remove(int id)
        {
            for (int index = 0; index < Items.Count; index++)
            {
                if (Items[index].Id == id)
                {
                    Items.RemoveAt(index);
                    return true;
                }
            }

            return false;
        }

        public Word? GetWordById(int id)
        {
            return GetById(id);
        }

        public Word? GetRandomWord(string difficulty)
        {
            List<Word> filteredWords = new List<Word>();

            foreach (Word word in Items)
            {
                if (word.Difficulty.Equals(difficulty, StringComparison.OrdinalIgnoreCase))
                {
                    filteredWords.Add(word);
                }
            }

            if (filteredWords.Count == 0)
            {
                return null;
            }

            Random rand = new Random();
            int index = rand.Next(filteredWords.Count);
            return filteredWords[index];
        }
    }
}