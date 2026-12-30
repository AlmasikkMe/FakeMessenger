using System;
using FakeMessenger.Core.Entities;
using Microsoft.Data.Sqlite;

namespace FakeMessenger.Core.DatabaseRepositories;

public class ChatMembersSqlite : BaseDatabaseRepository<User>
{
    private readonly SqliteConnectionStringBuilder connectionStringBuilder;

    public ChatMembersSqlite(string filePath)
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

        command.CommandText = """SELECT Username FROM members""";

        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            yield return reader.GetString(0);
        }
    }

    public override bool TryGetValue(string key, out User value)
    {
        throw new NotSupportedException("Невозможно получить данные о пользователе со списка участников чата.");
    }

    protected override void AddToDatabase(User value)
    {
        using SqliteConnection connection = new(connectionStringBuilder.ConnectionString);
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """INSERT INTO members (Username) VALUES (@username)""";
        command.Parameters.AddWithValue("@username", value.Username);

        command.ExecuteNonQuery();
    }

    protected override void ClearDatabase()
    {
        using SqliteConnection connection = new(connectionStringBuilder.ConnectionString);
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """DELETE FROM members""";

        command.ExecuteNonQuery();
    }

    protected override void DeleteFromDatabase(string key)
    {
        using SqliteConnection connection = new(connectionStringBuilder.ConnectionString);
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """DELETE FROM members WHERE Username = @username""";
        command.Parameters.AddWithValue("@username", key);

        command.ExecuteNonQuery();
    }

    protected override void InitDatabase()
    {
        if (!File.Exists(connectionStringBuilder.DataSource)) throw new InvalidOperationException("Файл базы данных данного чата не найден.");

        using SqliteConnection connection = new(connectionStringBuilder.ConnectionString);
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS members
            (
                Username TEXT NOT NULL PRIMARY KEY
            ) WITHOUT ROWID;
            """;

        command.ExecuteNonQuery();
    }
}
