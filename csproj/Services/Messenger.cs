using FakeMessenger.Core.DatabaseRepositories;
using FakeMessenger.Core.Entities;

namespace FakeMessenger.Services;

public class Messenger(IDatabaseRepository<User> contactsRepos,
                       IDatabaseRepository<Chat> chatRepos,
                       User? user = null) : IDatabaseMessenger
{
    public User User { get; } = user ?? new("@FakeChat", "Вы");
    public IDatabaseRepository<User> ContactsRopository { get; } = contactsRepos;
    public IDatabaseRepository<Chat> ChatsRepository { get; } = chatRepos;
}
