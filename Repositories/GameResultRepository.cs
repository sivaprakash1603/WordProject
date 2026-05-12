using System;
using System.Collections.Generic;
using Npgsql;
using WordProject.Data;
using WordProject.Models;

namespace WordProject.Repositories
{
    internal class GameResultRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public GameResultRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public bool SaveGameResult(GameResult result)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO game_results (user_id, word_id, word, difficulty, attempts_used, score, won, played_at)
                        VALUES (@userId, @wordId, @word, @difficulty, @attemptsUsed, @score, @won, @playedAt);";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", result.UserId);
                        command.Parameters.AddWithValue("@wordId", result.WordId);
                        command.Parameters.AddWithValue("@word", result.Word);
                        command.Parameters.AddWithValue("@difficulty", result.Difficulty);
                        command.Parameters.AddWithValue("@attemptsUsed", result.AttemptsUsed);
                        command.Parameters.AddWithValue("@score", result.Score);
                        command.Parameters.AddWithValue("@won", result.Won);
                        command.Parameters.AddWithValue("@playedAt", result.PlayedAt);

                        int result_rows = command.ExecuteNonQuery();
                        return result_rows > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving game result: {ex.Message}");
                    return false;
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        public List<GameResult> GetUserGameResults(int userId)
        {
            var results = new List<GameResult>();

            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = @"
                        SELECT id, user_id, word_id, word, difficulty, attempts_used, score, won, played_at
                        FROM game_results
                        WHERE user_id = @userId
                        ORDER BY played_at DESC;";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(new GameResult
                                {
                                    Id = (int)reader["id"],
                                    UserId = (int)reader["user_id"],
                                    WordId = (int)reader["word_id"],
                                    Word = (string)reader["word"],
                                    Difficulty = (string)reader["difficulty"],
                                    AttemptsUsed = (int)reader["attempts_used"],
                                    Score = (int)reader["score"],
                                    Won = (bool)reader["won"],
                                    PlayedAt = (DateTime)reader["played_at"]
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving game results: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }

            return results;
        }

        public int GetTotalScoreByUser(int userId)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = "SELECT COALESCE(SUM(score), 0) FROM game_results WHERE user_id = @userId;";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);
                        var result = command.ExecuteScalar();
                        return result != null ? (int)(long)result : 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error calculating total score: {ex.Message}");
                    return 0;
                }
                finally
                {
                    connection.Close();
                }
            }
        }
    }
}
