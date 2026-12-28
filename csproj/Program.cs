using FakeMessenger.Services;
using FakeMessenger.Core.Repositories;
using FakeMessenger.FileRepository.Xml;
using FakeMessenger.UI;
#if WINDOWS
using FakeMessenger.UI.WpfUI;
#endif

try
{
    XmlSerializer xmlSerializer = new();

    XmlFileRepository xmlFileRepository = new(xmlSerializer);
    UsersRepository usersRepository = new();
    ChatsRepository chatsRepository = new();

    ICollectionMessenger messenger = new(xmlFileRepository, usersRepository, chatsRepository);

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