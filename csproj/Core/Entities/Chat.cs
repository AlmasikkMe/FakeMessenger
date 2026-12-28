using System.Data;
using Avalonia.Input;
using FakeMessenger.Core.Repositories;

namespace FakeMessenger.Core.Entities;

public struct Chat
{
    public string ChatName
    {
        get;
        set
        {
            string chatName = value.Trim();
            chatName = chatName.Replace("@", "$");
            if (!chatName.StartsWith("$")) chatName = $"${chatName}";

            if (chatName.Skip(1).All(char.IsAsciiLetterOrDigit))
            {
                if (chatName.Length - 1 is >= 5 and <= 20) field = chatName;
                else throw new ArgumentException("Уникальное имя чата должно содержать от 5 до 20 символов (не считая $)");
            }
            else throw new ArgumentException("Уникальное имя чата допускает только латинские символы или цифры");
        }
    }
    public string Name
    {
        get;
        set => field = !value.IsWhiteSpace() ? value.Trim() : throw new ArgumentException("Название чата не может быть пустым");
    }

    public UsersRepository MembersRepository = new();
    public MessagesRepository MessagesRepository = new();

    public List<string> MembersUsernames;
    public List<string> MessagesIds;

    public Chat(string chatName, string name)
    {
        ChatName = chatName;
        Name = name;
    }
}
