using System.IO;
using Avalonia.Controls;
using FakeMessenger.Core.Entities;
using Microsoft.Data.Sqlite;

namespace FakeMessenger.Core.DatabaseRepositories;

public class ChatsSqlite : BaseDatabaseRepository<Chat>
{
    protected override void InitDatabase()
    {
        Directory.CreateDirectory("chats");
    }

    public override bool TryGetValue(string chatname, out Chat chat)
    {
        using SqliteConnection connection = new(GenerateConnectionString(chatname));

        connection.Open();
        using SqliteCommand ChatInfoGetCommand = connection.CreateCommand();

        ChatInfoGetCommand.CommandText = """
            SELECT Name FROM chat_info;
            """;

        using SqliteDataReader ChatInfoReader = ChatInfoGetCommand.ExecuteReader();
        if (ChatInfoReader.Read())
        {
            string name = ChatInfoReader.GetString(0);

            chat = new(chatname, name);

            using SqliteCommand MembersGetCommand = connection.CreateCommand();
            MembersGetCommand.CommandText = """
                SELECT Username FROM members;
                """;
            
            using SqliteDataReader MembersReader = MembersGetCommand.ExecuteReader();
            while (MembersReader.Read())
            {
                chat.MembersUsernames.Add(MembersReader.GetString(0));
            }

            using SqliteCommand MessagesGetCommand = connection.CreateCommand();
            MessagesGetCommand.CommandText = """
                SELECT Id FROM messages;
                """;
            
            using SqliteDataReader MessagesReader = MessagesGetCommand.ExecuteReader();
            while (MessagesReader.Read())
            {
                chat.MessagesIds.Add(MessagesReader.GetString(0));
            }

            return true;
        }
        else
        {
            chat = default;
            return false;
        }
    }

    public override IEnumerable<string> EnumerateKeys()
    {
        if (!Directory.Exists("chats"))
        {
            yield break;
        }

        IEnumerable<string> dbFiles = Directory.EnumerateFiles("chats", "*.db");

        foreach (string filePath in dbFiles)
        {
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            yield return fileName;
        }
    }

    protected override void AddToDatabase(Chat chat)
    {
        using SqliteConnection connection = new(GenerateConnectionString(chat.ChatName));
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS chat_info 
            ( 
                Lock INTEGER PRIMARY KEY CHECK (Lock = 1), 
                Name TEXT NOT NULL
            );

            INSERT INTO chat_info (Name) VALUES (@name)

            CREATE TABLE IF NOT EXISTS members
            (
                Username TEXT NOT NULL PRIMARY KEY
            ) WITHOUT ROWID;

            CREATE TABLE IF NOT EXISTS messages
            (
                Id TEXT NOT NULL PRIMARY KEY,
                Sender TEXT NOT NULL,
                Text TEXT,
                Type TEXT NOT NULL DEFAULT 'text',
                Timestamp INTEGER NOT NULL
            ) WITHOUT ROWID;

            CREATE INDEX IF NOT EXISTS idx_messages_timestamp ON messages(Timestamp);
            """;

        command.Parameters.AddWithValue("@name", chat.Name);

        command.ExecuteNonQuery();
    }

    protected override void DeleteFromDatabase(string chatname)
    {
        File.Delete(GenerateFilePath(chatname));
    }
    
    protected override void ClearDatabase()
    {
        Directory.Delete("chats");
        InitDatabase();
    }

    private string GenerateFilePath(string chatname)
    {
        return $"chats/{chatname}.db";
    }
    private string GenerateConnectionString(string chatname)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = GenerateFilePath(chatname),
        };

        return builder.ConnectionString;
    }
}
