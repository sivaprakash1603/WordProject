using System;
using System.Collections.Generic;
using Npgsql;
using WordProject.Data;
using WordProject.Models;

namespace WordProject.Repositories
{
    internal class WordRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public WordRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public Word? GetRandomWord(string difficulty)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = @"
                        SELECT id, text, clue, difficulty 
                        FROM words 
                        WHERE difficulty = @difficulty 
                        ORDER BY RANDOM() 
                        LIMIT 1;";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@difficulty", difficulty);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Word(
                                    (int)reader["id"],
                                    (string)reader["text"],
                                    (string)reader["clue"],
                                    (string)reader["difficulty"]
                                );
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving word: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }

            return null;
        }

        public List<Word> GetAllWords()
        {
            var words = new List<Word>();

            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = "SELECT id, text, clue, difficulty FROM words;";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                words.Add(new Word(
                                    (int)reader["id"],
                                    (string)reader["text"],
                                    (string)reader["clue"],
                                    (string)reader["difficulty"]
                                ));
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving words: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }

            return words;
        }

        public Word? GetWordById(int id)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = "SELECT id, text, clue, difficulty FROM words WHERE id = @id;";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Word(
                                    (int)reader["id"],
                                    (string)reader["text"],
                                    (string)reader["clue"],
                                    (string)reader["difficulty"]
                                );
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving word by id: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }

            return null;
        }
    }
}
