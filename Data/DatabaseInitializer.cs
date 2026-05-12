using Npgsql;

namespace WordProject.Data
{
    public class DatabaseInitializer
    {
        private readonly DatabaseConnection _dbConnection;

        public DatabaseInitializer(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public void CreateTablesIfNotExist()
        {
            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    // Create Users table
                    string createUsersTable = @"
                        CREATE TABLE IF NOT EXISTS users (
                            id SERIAL PRIMARY KEY,
                            username VARCHAR(100) UNIQUE NOT NULL,
                            password VARCHAR(255) NOT NULL,
                            created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                        );";

                    using (var command = new NpgsqlCommand(createUsersTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Create Words table
                    string createWordsTable = @"
                        CREATE TABLE IF NOT EXISTS words (
                            id SERIAL PRIMARY KEY,
                            text VARCHAR(100) NOT NULL,
                            clue TEXT NOT NULL,
                            difficulty VARCHAR(50) NOT NULL
                        );";

                    using (var command = new NpgsqlCommand(createWordsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Create GameResults table
                    string createGameResultsTable = @"
                        CREATE TABLE IF NOT EXISTS game_results (
                            id SERIAL PRIMARY KEY,
                            user_id INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
                            word_id INT NOT NULL REFERENCES words(id),
                            word VARCHAR(100) NOT NULL,
                            difficulty VARCHAR(50) NOT NULL,
                            attempts_used INT NOT NULL,
                            score INT NOT NULL,
                            won BOOLEAN NOT NULL,
                            played_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                        );";

                    using (var command = new NpgsqlCommand(createGameResultsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    Console.WriteLine("Tables created successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating tables: {ex.Message}");
                    throw;
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        public void SeedWordsIfEmpty()
        {
            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    // Check if words table is empty
                    string countQuery = "SELECT COUNT(*) FROM words;";
                    using (var command = new NpgsqlCommand(countQuery, connection))
                    {
                        var result = command.ExecuteScalar();
                        int count = result != null ? (int)(long)result : 0;
                        if (count > 0)
                        {
                            Console.WriteLine("Words already seeded.");
                            return;
                        }
                    }

                    // Insert seed words
                    string insertWords = @"
                        INSERT INTO words (text, clue, difficulty) VALUES
                        ('Apple', 'A sweet, crisp fruit commonly eaten fresh.', 'Easy'),
                        ('Table', 'A piece of furniture with a flat top and legs.', 'Easy'),
                        ('River', 'A large natural stream of water flowing to the sea.', 'Easy'),
                        ('Cloud', 'A visible mass of condensed water vapor in the sky.', 'Easy'),
                        ('Bread', 'A staple food made from flour, water, and yeast.', 'Easy'),
                        ('Light', 'Visible radiant energy that makes sight possible.', 'Medium'),
                        ('Phone', 'A device used for voice or data communication.', 'Medium'),
                        ('Stone', 'A small piece of rock or a unit of building material.', 'Medium'),
                        ('Piano', 'A large musical keyboard instrument.', 'Medium'),
                        ('Metal', 'A solid material that is typically hard and shiny.', 'Medium'),
                        ('Fjord', 'A narrow inlet of the sea between steep cliffs.', 'Difficult'),
                        ('Crypt', 'An underground room or vault beneath a church.', 'Difficult'),
                        ('Nymph', 'A mythological spirit of nature often in the form of a young woman.', 'Difficult'),
                        ('Glyph', 'A symbolic figure or character carved or inscribed.', 'Difficult'),
                        ('Joust', 'To engage in combat on horseback with lances.', 'Difficult');";

                    using (var command = new NpgsqlCommand(insertWords, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    Console.WriteLine("Words seeded successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error seeding words: {ex.Message}");
                    throw;
                }
                finally
                {
                    connection.Close();
                }
            }
        }
    }
}
