using FakeMessenger.Core.DatabaseRepositories;
using FakeMessenger.Core.Entities;

namespace FakeMessenger.Services;

public interface IDatabaseMessenger
{
    public User User { get; }
    public IDatabaseRepository<User> ContactsRopository { get; }
    public IDatabaseRepository<Chat> ChatsRepository { get; }
    public FileRepository.FileRepository FileRepository { get; }
}