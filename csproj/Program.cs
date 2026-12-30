using FakeMessenger.Services;
using FakeMessenger.Core.DatabaseRepositories;
using FakeMessenger.UI;

UsersSqlite usersRepository = new();
ChatsSqlite chatsRepository = new();

IDatabaseMessenger messenger = new Messenger(usersRepository, chatsRepository);

IUserInterface userInterface = new FakeMessenger.UI.ConsoleUI.ConsoleUI(messenger);

userInterface.Run();