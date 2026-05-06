using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WordProject.Models
{
    internal class Word
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public string Clue { get; set; }

        public string Difficulty { get; set; }

        public Word(int id, string text, string clue, string difficulty = "Medium")
        {
            Id = id;
            Text = text;
            Clue = clue;
            Difficulty = difficulty;
        }

        public override string ToString()
        {
            return $"Word: {Text}, Clue: {Clue}, Difficulty: {Difficulty}";
        }


    }
}