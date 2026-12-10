using Microsoft.Data.Sqlite;
using no_record_found.Database;
using no_record_found.Models;

namespace no_record_found.Services
{
    public class SaveService
    {
        public void SaveProgress(GameProgress progress)
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string query = @"
                    INSERT INTO GameProgress
                    (ProgressID, CurrentScene, CurrentDialogue, IsCompleted)
                    VALUES
                    (@id, @scene, @dialogue, @completed)
                    ON CONFLICT(ProgressID)
                    DO UPDATE SET
                        CurrentScene = @scene,
                        CurrentDialogue = @dialogue,
                        IsCompleted = @completed;
                ";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", progress.ProgressID);
                    command.Parameters.AddWithValue("@scene", progress.CurrentScene);
                    command.Parameters.AddWithValue("@dialogue", progress.CurrentDialogue);
                    command.Parameters.AddWithValue("@completed", progress.IsCompleted ? 1 : 0);

                    command.ExecuteNonQuery();
                }
            }
        }

        public GameProgress LoadProgress()
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string query = @"
                    SELECT * FROM GameProgress
                    WHERE ProgressID = 1;
                ";

                using (var command = new SqliteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new GameProgress
                        {
                            ProgressID = reader.GetInt32(0),
                            CurrentScene = reader.GetInt32(1),
                            CurrentDialogue = reader.GetInt32(2),
                            IsCompleted = reader.GetInt32(3) == 1
                        };
                    }
                }
            }

            return new GameProgress();
        }
    }
}