using WordProject.Data;
using WordProject.Interfaces;
using WordProject.Services;
using WordProject.Repositories;

namespace WordProject
{
    internal class Program
    {
        private readonly DatabaseConnection _dbConnection;
        private readonly DatabaseInitializer _dbInitializer;
        private readonly UserRepository _userRepository;
        private readonly IGameInteract _gameInteract;

        private string ConnectionString = "Host=localhost;Port=5432;Database=wordgame;Username=postgres;Password=postgres";

        public Program()
        {
            _dbConnection = new DatabaseConnection(ConnectionString);
            _dbInitializer = new DatabaseInitializer(_dbConnection);
            _userRepository = new UserRepository(_dbConnection);
            _gameInteract = new GameService(_dbConnection);
        }

        public static void Main(string[] args)
        {
            try
            {
                new Program().Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Application error: {ex.Message}");
            }
        }

        private void Run()
        {
            try
            {
                // Initialize database
                Console.WriteLine("Initializing database...");
                _dbConnection.InitializeDatabase();
                _dbInitializer.CreateTablesIfNotExist();
                _dbInitializer.SeedWordsIfEmpty();

                // Show welcome message
                DisplayWelcome();

                // Authenticate or register user
                int userId = AuthenticateUser();
                if (userId == -1)
                {
                    Console.WriteLine("Authentication failed. Exiting.");
                    return;
                }

                // Start the game
                _gameInteract.StartGame(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void DisplayWelcome()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("====================================");
            Console.WriteLine("  Welcome to Word Guessing Game!");
            Console.WriteLine("====================================");
            Console.ResetColor();
            Console.WriteLine();
        }

        private int AuthenticateUser()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("3. Exit");
                Console.ResetColor();
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        return LoginUser();
                    case "2":
                        return RegisterUser();
                    case "3":
                        return -1;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.\n");
                        break;
                }
            }
        }

        private int LoginUser()
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter password: ");
            string password = Console.ReadLine() ?? string.Empty;

            if (_userRepository.AuthenticateUser(username, password))
            {
                var user = _userRepository.GetUserByUsername(username);
                if (user != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Login successful! Welcome, {username}!\n");
                    Console.ResetColor();
                    return user.Id;
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid username or password.\n");
            Console.ResetColor();
            return -1;
        }

        private int RegisterUser()
        {
            Console.Write("Enter a new username: ");
            string username = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Username cannot be empty.\n");
                Console.ResetColor();
                return -1;
            }

            if (_userRepository.UserExists(username))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Username already exists. Please choose a different one.\n");
                Console.ResetColor();
                return -1;
            }

            Console.Write("Enter a password: ");
            string password = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Password cannot be empty.\n");
                Console.ResetColor();
                return -1;
            }

            if (_userRepository.CreateUser(username, password))
            {
                var user = _userRepository.GetUserByUsername(username);
                if (user != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Account created successfully! Welcome, {username}!\n");
                    Console.ResetColor();
                    return user.Id;
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Registration failed. Please try again.\n");
            Console.ResetColor();
            return -1;
        }
    }
}

