using Npgsql;
using WordProject.Data;
using WordProject.Models;

namespace WordProject.Repositories
{
    internal class UserRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public UserRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public User? GetUserByUsername(string username)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = "SELECT id, username, password, created_at FROM users WHERE username = @username;";
                    
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    Id = (int)reader["id"],
                                    Username = (string)reader["username"],
                                    Password = (string)reader["password"],
                                    CreatedAt = (DateTime)reader["created_at"]
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving user: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }

            return null;
        }

        public bool UserExists(string username)
        {
            return GetUserByUsername(username) != null;
        }

        public bool CreateUser(string username, string password)
        {
            if (UserExists(username))
            {
                Console.WriteLine("Username already exists.");
                return false;
            }

            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO users (username, password, created_at) VALUES (@username, @password, @createdAt);";
                    
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);
                        command.Parameters.AddWithValue("@createdAt", DateTime.UtcNow);
                        
                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating user: {ex.Message}");
                    return false;
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        public bool AuthenticateUser(string username, string password)
        {
            var user = GetUserByUsername(username);
            if (user != null && user.Password == password)
            {
                return true;
            }
            return false;
        }
    }
}
