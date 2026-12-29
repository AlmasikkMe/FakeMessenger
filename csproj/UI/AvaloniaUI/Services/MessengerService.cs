using System.Collections.ObjectModel;
using System.Collections.Specialized;
using FakeMessenger.Services;
using FakeMessenger.Core.Entities;
using Avalonia;
using FakeMessenger.Core.DatabaseRepositories;


namespace FakeMessenger.UI.AvaloniaUI.Services;

internal sealed class MessengerService : IAppService
{
    public User CurrentUser => _messenger.User;
    public ObservableCollection<Chat> Chats { get; private set; }
    public ObservableCollection<User> Contacts { get; private set; }

    private IDatabaseMessenger _messenger;

    internal MessengerService(IDatabaseMessenger messenger)
    {
        _messenger = messenger;

        Chats = LoadFromRepository(_messenger.ChatsRepository);
        _messenger.ChatsRepository.CollectionChanged += UpdateChats;

        Contacts = LoadFromRepository(_messenger.ContactsRopository);
        _messenger.ContactsRopository.CollectionChanged += UpdateContacts;
    }

    private ObservableCollection<T> LoadFromRepository<T>(IDatabaseRepository<T> repository)
    {
        IEnumerable<string> keys = repository.EnumerateKeys();
        IEnumerable<T> items = keys.Select(chatname =>
        {
            repository.TryGetValue(chatname, out T item);
            return item;
        });
        
        return new(items);
    }

    private void UpdateChats(object? sender, NotifyCollectionChangedEventArgs e)
    {
        Application.Current?.Dispatcher.Invoke(() => UpdateObservableCollection(_messenger.ChatsRepository, Chats, e));
    }

    private void UpdateContacts(object? sender, NotifyCollectionChangedEventArgs e)
    {
        Application.Current?.Dispatcher.Invoke(() => UpdateObservableCollection(_messenger.ContactsRopository, Contacts, e));
    }

    public static void UpdateObservableCollection<T>(IDatabaseRepository<T> sourceRepository,
                                                     ObservableCollection<T> collection, 
                                                     NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                if (e.NewItems is null) break;
                foreach (T item in e.NewItems) collection.Insert(e.NewStartingIndex, item);
                break;

            case NotifyCollectionChangedAction.Remove:
                if (e.OldItems is null) break;
                foreach (T item in e.OldItems) collection.Remove(item);
                break;

            case NotifyCollectionChangedAction.Reset:
                collection.Clear();
                foreach (string key in sourceRepository.EnumerateKeys()) 
                {
                    sourceRepository.TryGetValue(key, out T item);
                    collection.Add(item);
                }
                break;
        }
    }

    public void CreateContact(string username, string firstName, string lastName)
    {
        _messenger.ContactsRopository.Add(new(username, firstName, lastName));
    }
    public void CreateGroup(string chatName, string groupName, List<User> members)
    {
        Chat group = new(chatName, groupName);
        foreach (User member in members) group.MembersRepository.Add(member);

        _messenger.ChatsRepository.Add(group);
    }
    public void CreatePersonalChat(User contact)
    {
        Chat chat = new(contact.Username, contact.FullName);
        chat.MembersRepository.Add(CurrentUser);
        chat.MembersRepository.Add(contact);
        _messenger.ChatsRepository.Add(chat);
    }
    public void SendMessage(User sender, Chat chat, string text, string type = "text", DateTime? dateTime = null)
    {
        Message message = new(sender) {
            Text = text,
            Type = type,
            DateTime = dateTime ?? DateTime.Now
        };

        chat.MessagesRepository.Add(message);
    }
    public void RemoveChat(Chat chat)
    {
        _messenger.ChatsRepository.Remove(chat.ChatName);
    }
    public void RemoveContact(User contact)
    {
        _messenger.ContactsRopository.Remove(contact.Username);
    }
}