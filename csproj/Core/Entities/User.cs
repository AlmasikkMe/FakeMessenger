namespace FakeMessenger.Core.Entities;

public struct User
{
    public User(string username, string firstName, string lastName = "")
    {
        Username = username;
        FirstName = firstName;
        LastName = lastName;
    }

    public string Username
    {
        get;
        set
        {
            string username = value.Trim();
            if (!username.StartsWith("@")) username = $"@{username}";

            if (username.Skip(1).All(char.IsAsciiLetterOrDigit))
            {
                if (username.Length - 1 is >= 5 and <= 20) field = username;
                else throw new ArgumentException("Имя пользователя должно содержать от 5 до 20 символов (не считая @)");
            }
            else throw new ArgumentException("Имя пользователя допускает только латинские символы или цифры");
        }
    }

    public string FirstName
    {
        get => !IsDeleted ? field : "Удалённый пользователь";
        set => field = !value.IsWhiteSpace() ? value.Trim() : throw new ArgumentException("Имя не может быть пустым");
    }
    public string LastName
    {
        get => !IsDeleted ? field : string.Empty;
        set => field = value.Trim();
    }
    public string FullName => $"{FirstName} {LastName}".Trim();

    public bool IsDeleted = false;
}
