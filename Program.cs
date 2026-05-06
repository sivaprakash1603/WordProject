using System.Security.Cryptography.X509Certificates;
using WordProject.Interfaces;
using WordProject.Models;
using WordProject.Services;


namespace WordProject
{
	internal class Program
	{
        IGameInteract gameInteract;

        public Program()
        {
            gameInteract = new GameService();
        }
		public static void Main(string[] args)
        {
            new Program().gameInteract.StartGame();
        }
	}
}
