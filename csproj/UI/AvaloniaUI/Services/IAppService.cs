using System.Collections.ObjectModel;
using FakeMessenger.Core.Entities;

namespace FakeMessenger.UI.AvaloniaUI.Services;

/// <summary>
/// Абстракция над ядром мессенджера.
/// Реализуйте этот интерфейс, обернув ваш класс Messenger.
/// </summary>
public interface IAppService
{
    User CurrentUser { get; }
    ObservableCollection<Chat> Chats { get; }
    ObservableCollection<User> Contacts { get; }

    User GetContact(string username);
    void CreateContact(string username, string firstName, string lastName);
    void CreateGroup(string chatName, string groupName, List<string> membersUsernames);
    void CreatePersonalChat(User contact);
    void SendMessage(string senderUsername, Chat chat, string text, string type = "text", DateTime? dateTime = null);
    void RemoveMessage(Message message, Chat chat);
    void RemoveChat(string chatname);
    void RemoveContact(string username);
}