using FakeMessenger.Core.DatabaseRepositories;
using FakeMessenger.Core.Entities;
using FakeMessenger.Core.Repositories;

namespace FakeMessenger.Services;

public interface ICollectionMessenger
{
    public User User { get; }
    public ICollectionRepository<User> ContactsRopository { get; }
    public ICollectionRepository<Chat> ChatsRepository { get; }
    public FileRepository.FileRepository FileRepository { get; }
}