using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace no_record_found.Database
{
    public static class DatabaseManager
    {
        private static readonly string DbFolder =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "NoRecordFound"
            );

        private static readonly string DbPath =
            Path.Combine(DbFolder, "game.db");

        public static string ConnectionString =>
            $"Data Source={DbPath}";

        public static void Initialize()
        {
            Directory.CreateDirectory(DbFolder);

            using (var connection =
                new SqliteConnection(ConnectionString))
            {
                connection.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Inventory
                    (
                        ItemID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ItemKey TEXT NOT NULL UNIQUE,
                        ItemName TEXT NOT NULL,
                        Description TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Journal
                    (
                        JournalID INTEGER PRIMARY KEY AUTOINCREMENT,
                        EntryTitle TEXT NOT NULL,
                        EntryContent TEXT NOT NULL,
                        EntryDate TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS GameProgress
                    (
                        ProgressID INTEGER PRIMARY KEY,
                        CurrentScene INTEGER NOT NULL,
                        CurrentDialogue INTEGER NOT NULL,
                        IsCompleted INTEGER NOT NULL DEFAULT 0
                    );
                ";

                using (var command =
                    new SqliteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}