using FakeMessenger.Services;
using FakeMessenger.Core.Repositories;
using FakeMessenger.Core.DatabaseRepositories;
using FakeMessenger.FileRepository.Xml;
using FakeMessenger.UI;
#if WINDOWS
using FakeMessenger.UI.WpfUI;
#endif

try
{
    XmlSerializer xmlSerializer = new();

    UsersSqlite usersRepository = new();
    ChatsSqlite chatsRepository = new();

    IDatabaseMessenger messenger = new Messenger(usersRepository, chatsRepository);

    IUserInterface userInterface = new FakeMessenger.UI.ConsoleUI.ConsoleUI(messenger);

    userInterface.Run();
}
finally
{
#if WINDOWS
    System.Windows.Application app = System.Windows.Application.Current;
    app?.Dispatcher.Invoke(() => app.Shutdown());
#endif
}