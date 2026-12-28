using System;
using System.IO;
using Avalonia.Controls;
using FakeMessenger.Core.Entities;
using Microsoft.Data.Sqlite;

namespace FakeMessenger.Core.DatabaseRepositories;

public class MessagesSqlite : BaseDatabaseRepository<Message>
{
    private readonly SqliteConnectionStringBuilder connectionStringBuilder;

    public MessagesSqlite(string filePath)
    {
        connectionStringBuilder = new()
        {
            DataSource = filePath
        };
    }

    public override IEnumerable<string> EnumerateKeys()
    {
        using SqliteConnection connection = new(connectionStringBuilder.ConnectionString);
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """SELECT Id FROM messages""";

        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            yield return reader.GetString(0);
        }
    }

    public override bool TryGetValue(string key, out Message value)
    {
        throw new NotImplementedException();
    }

    protected override void AddToDatabase(Message value)
    {
        using SqliteConnection connection = new(connectionStringBuilder.ConnectionString);
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO messages (Id, Sender, Text, Type, Timestamp)
            VALUES (@id, @sender, @text, @type, @timestamp)
            """;
        command.Parameters.AddWithValue("@id", value.Guid);
        command.Parameters.AddWithValue("@sender", value.Sender.Username);
        command.Parameters.AddWithValue("@text", value.Text);
        command.Parameters.AddWithValue("@type", value.Type);
        command.Parameters.AddWithValue("@timestamp", ((DateTimeOffset)value.DateTime).ToUnixTimeSeconds());

        command.ExecuteNonQuery();
    }

    protected override void ClearDatabase()
    {
        using SqliteConnection connection = new(connectionStringBuilder.ConnectionString);
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """DELETE FROM messages""";

        command.ExecuteNonQuery();
    }

    protected override void DeleteFromDatabase(string key)
    {
        using SqliteConnection connection = new(connectionStringBuilder.ConnectionString);
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """DELETE FROM messages WHERE Id = @id""";
        command.Parameters.AddWithValue("@id", key);

        command.ExecuteNonQuery();
    }

    protected override void InitDatabase()
    {
        if (!File.Exists(connectionStringBuilder.DataSource)) throw new InvalidOperationException("Файл базы данных данного чата не найден.");

        using SqliteConnection connection = new(connectionStringBuilder.ConnectionString);
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS messages
            (
                Id TEXT NOT NULL PRIMARY KEY,
                Sender TEXT NOT NULL,
                Text TEXT,
                Type TEXT NOT NULL DEFAULT 'text',
                Timestamp INTEGER NOT NULL
            ) WITHOUT ROWID;
            """;

        command.ExecuteNonQuery();
    }
}
