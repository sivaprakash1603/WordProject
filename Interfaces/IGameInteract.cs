using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WordProject.Interfaces
{
    internal interface IGameInteract
    {
        public void StartGame(int userId);
        public void EndGame();
        public void DisplayClue(string clue);
        public void DisplayMessage(string message);
        public string GetUserInput();
    }
}
