using System.Windows;
using FakeMessenger.UI.WpfUI.Services;
using FakeMessenger.Services;

namespace FakeMessenger.UI.WpfUI;

public partial class App : Application
{
    public static IAppService AppService { get; private set; } = null!;

    public App(ICollectionMessenger messenger)
    {
        AppService = new MessengerService(messenger);
    }
}