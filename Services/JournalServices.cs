using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using no_record_found.Database;
using no_record_found.Models;

namespace no_record_found.Services
{
    public class JournalService
    {
        public List<JournalEntry> GetEntries()
        {
            List<JournalEntry> entries = new List<JournalEntry>();

            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string sql = @"
                    SELECT JournalID, EntryTitle, EntryContent, EntryDate
                    FROM Journal
                    ORDER BY JournalID;
                ";

                using (var command = new SqliteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        entries.Add(new JournalEntry
                        {
                            JournalID = reader.GetInt32(0),
                            EntryTitle = reader.GetString(1),
                            EntryContent = reader.GetString(2),
                            EntryDate = reader.GetString(3)
                        });
                    }
                }
            }

            return entries;
        }

        public void UpdateEntry(JournalEntry entry)
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string sql = @"
                    UPDATE Journal
                    SET EntryTitle = @title,
                        EntryContent = @content
                    WHERE JournalID = @id;
                ";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@title", entry.EntryTitle);
                    command.Parameters.AddWithValue("@content", entry.EntryContent);
                    command.Parameters.AddWithValue("@id", entry.JournalID);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void AddEntry(JournalEntry entry)
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string sql = @"
            INSERT INTO Journal
            (EntryTitle, EntryContent, EntryDate)
            VALUES (@title, @content, @date);
        ";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@title", entry.EntryTitle);
                    command.Parameters.AddWithValue("@content", entry.EntryContent);
                    command.Parameters.AddWithValue("@date", entry.EntryDate);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteEntry(int journalID)
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string sql = "DELETE FROM Journal WHERE JournalID = @id;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", journalID);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void SeedPredefinedEntries()
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                using (var command = new SqliteCommand(@"
                    CREATE TABLE IF NOT EXISTS GameFlags
                    (
                        FlagKey TEXT PRIMARY KEY
                    );
                ", connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var check = new SqliteCommand(
                    "SELECT COUNT(*) FROM GameFlags WHERE FlagKey = 'JOURNAL_SEEDED';",
                    connection))
                {
                    if (System.Convert.ToInt32(check.ExecuteScalar()) > 0)
                        return;
                }

                var entries = new List<JournalEntry>
                {
                    new JournalEntry {
                        EntryTitle = "Father Tomas",
                        EntryDate = "1986-12-11 16:23",
                        EntryContent = "Met with Father Tomas earlier today. He seemed unusually concerned about the Wilson family and the circumstances surrounding their disappearance. He spoke carefully, almost as if he were choosing which details I was allowed to hear. Something about our conversation bothered me. I couldn't tell whether he was afraid of what happened to the family or afraid of what I might discover. I should have asked him more questions."
                    },
                    new JournalEntry {
                        EntryTitle = "Arrival",
                        EntryDate = "1986-12-11 18:01",
                        EntryContent = "I've arrived at the Wilson residence. The house is in worse condition than I expected. There's something unsettling about the silence inside. I brought my equipment and the information Father Tomas provided. I'll begin examining the rooms and looking for anything connected to the family's disappearance. I need to remain focused. This is still an investigation."
                    },
                    new JournalEntry {
                        EntryTitle = "The Family Photographs",
                        EntryDate = "1986-12-11 18:12",
                        EntryContent = "Found several old photographs belonging to the Wilson family. Four portraits in particular caught my attention. Something about them doesn't sit right with me. One photograph appears to have been deliberately altered. Someone went out of their way to conceal part of it. I need to examine these portraits more closely."
                    },
                    new JournalEntry {
                        EntryTitle = "Something Is Wrong",
                        EntryDate = "1986-12-11 18:27",
                        EntryContent = "I've found more belongings scattered throughout the house. Some seem to have been left exactly where they were decades ago. The photographs continue to bother me. I keep returning to them, trying to understand why someone would preserve these images while deliberately hiding certain details. I have a feeling I'm missing something important."
                    },
                    new JournalEntry {
                        EntryTitle = "The Passageway",
                        EntryDate = "1986-12-11 18:49",
                        EntryContent = "I encountered something in the passageway. I recognized the presence immediately. This wasn't an ordinary person. It was Gabriel. I tried to understand what I was seeing, but everything happened too quickly. I remember being overwhelmed. I can't remember what happened after that."
                    },
                    new JournalEntry {
                        EntryTitle = "3:03 AM",
                        EntryDate = "1986-12-12 03:03",
                        EntryContent = "I have regained consciousness. It's 3:03 in the morning. I don't know how long I've been unconscious, and I can't account for the time that has passed. The house is still here. I'm still inside it. I need to collect my thoughts and figure out what happened."
                    },
                    new JournalEntry {
                        EntryTitle = "The Four Portraits",
                        EntryDate = "1986-12-12 03:16",
                        EntryContent = "I've been looking at the four portraits again. I think I finally understand why they bothered me. One photograph is especially suspicious. The face has been scribbled out, but the damage looks deliberate. Whoever did it didn't want anyone identifying the person. Why would someone erase a member of their own family from a photograph?"
                    },
                    new JournalEntry {
                        EntryTitle = "Ferdinand Lewis Wilson",
                        EntryDate = "1986-12-12 03:29",
                        EntryContent = "I have found more information about Ferdinand Lewis Wilson. He served in the American military during the Second World War before settling in San Luis with his wife, Jovita Reyes-Wilson, and their children, Elena and Jun. The family disappeared on October 17, 1946. Ferdinand's past in America may be more important than I originally thought."
                    },
                    new JournalEntry {
                        EntryTitle = "What Happened Before",
                        EntryDate = "1986-12-12 03:41",
                        EntryContent = "Ferdinand grew up in Mandela County, America. That detail changes everything. Perhaps the disappearance wasn't the beginning of the family's troubles. Perhaps something had already been following Ferdinand long before he arrived here. I don't know what he experienced in America, but I suspect he carried something with him when he settled in the Philippines. I need to find out what Ferdinand knew."
                    },
                    new JournalEntry {
                        EntryTitle = "The Truth Behind the Photographs",
                        EntryDate = "1986-12-12 03:55",
                        EntryContent = "I finally understand why these photographs were kept. They are fragments of a history someone tried to leave behind. The unidentified infant, the altered photograph, the details surrounding Ferdinand's childhood, and the family's disappearance all point toward something that began long before October 17, 1946. Ferdinand may have known something was wrong. I came here looking for answers about a missing family. Now I'm beginning to wonder whether the family was ever truly alone."
                    }
                };

                using (var transaction = connection.BeginTransaction())
                {
                    foreach (JournalEntry entry in entries)
                    {
                        string sql = @"
                            INSERT INTO Journal
                            (EntryTitle, EntryContent, EntryDate)
                            VALUES (@title, @content, @date);
                        ";

                        using (var command =
                            new SqliteCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@title", entry.EntryTitle);
                            command.Parameters.AddWithValue("@content", entry.EntryContent);
                            command.Parameters.AddWithValue("@date", entry.EntryDate);
                            command.ExecuteNonQuery();
                        }
                    }

                    using (var command = new SqliteCommand(
                        "INSERT INTO GameFlags (FlagKey) VALUES ('JOURNAL_SEEDED');",
                        connection, transaction))
                    {
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }
    }
}