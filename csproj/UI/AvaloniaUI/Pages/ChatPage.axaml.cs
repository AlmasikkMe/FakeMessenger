using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using FakeMessenger.Core.Entities;
using FakeMessenger.Services;
using FakeMessenger.UI.AvaloniaUI.Services;

namespace FakeMessenger.UI.AvaloniaUI.Pages;

public partial class ChatPage : ContentPage
{
    public ObservableCollection<Message> Messages { get; set; }
    private readonly Chat _chat;
    private Message? _editing = null;
    private IAppService? _appService;
    private INavigation? _navigation;


    public ChatPage(Chat chat)
    {
        _navigation = (Application.Current as App)?.Navigation;
        _appService = (Application.Current as App)?.AppService;

        Loaded += ChatPage_Loaded;
        Unloaded += ChatPage_Unloaded;

        _editing = null;
        _chat = chat;
        Messages = MessengerService.LoadFromRepository(chat.MessagesRepository);

        DataContext = this;

        InitializeComponent();

        MessageSenderComboBox.ItemsSource = chat.MembersRepository.EnumerateKeys();
        MessageSenderComboBox.SelectedIndex = 0;
    }

    public ChatPage() : this(new Chat("@example", "chat")) { }


    private void ChatPage_Loaded(object? sender, RoutedEventArgs e)
    {
        ChatTitleTextBlock.Text = _chat.Name;
        MessageDatePicker.SelectedDate = DateTime.Now.Date;
        MessageTimeBox.Text = DateTime.Now.ToString("HH:mm:ss");

        _chat.MessagesRepository.CollectionChanged -= MessagesRepository_CollectionChanged;
        _chat.MessagesRepository.CollectionChanged += MessagesRepository_CollectionChanged;
    }

    private void ChatPage_Unloaded(object? sender, RoutedEventArgs e)
    {
        _chat.MessagesRepository.CollectionChanged -= MessagesRepository_CollectionChanged;
    }

    private void MessagesRepository_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        Application.Current?.Dispatcher.Invoke(() =>
            MessengerService.UpdateObservableCollection(
                _chat.MessagesRepository, Messages, e
            )
        );
    }

    private void Send_Click(object? sender, RoutedEventArgs e)
    {
        SendMessage();
    }

    private void MessageTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            SendMessage();
            e.Handled = true;
        }
    }

    private void SendMessage()
    {
        string senderUsername = MessageSenderComboBox.SelectedItem?.ToString() ?? string.Empty;
        string text = MessageTextBox.Text.Trim();
        
        DateTime dateTime = DateTime.Now;
        if (MessageDatePicker.SelectedDate is DateTime date) dateTime = date;
        if (TimeSpan.TryParseExact(MessageTimeBox.Text, @"hh\:mm\:ss", null, out var time)) dateTime = dateTime.Date + time;

        if (text.IsWhiteSpace())
        {
            return;
        }

        if (_editing is Message editingMessage)
        {
            _appService.RemoveMessage(editingMessage, _chat);
            _editing = null;
        }
        
        _appService.SendMessage(senderUsername, _chat, text, dateTime: dateTime);

        MessageTextBox.Clear();
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        _navigation?.PopAsync();
    }

    private void MessageCopy_Click(object sender, RoutedEventArgs e)
    {
        StringBuilder sb = new();
        foreach (Message message in MessagesListBox.SelectedItems)
            sb.AppendLine(message.Text);

        Task.Run(() => ClipboardCopy(sb.ToString()));
    }

    private async Task ClipboardCopy(string text)
    {
        if (TopLevel.GetTopLevel(this)?.Clipboard is IClipboard clipboard)
            await clipboard.SetTextAsync(text);
    }

    private void MessageEdit_Click(object sender, RoutedEventArgs e)
    {
        if (MessagesListBox.SelectedItem is Message message)
        {
            _editing = message;
            MessageTextBox.Text = message.Text;
            MessageSenderComboBox.SelectedItem = message.Sender.FirstName;
            MessageDatePicker.SelectedDate = message.DateTime.Date;
            MessageTimeBox.Text = message.DateTime.ToString("HH:mm:ss");

        }
    }

    private void MessageDelete_Click(object sender, RoutedEventArgs e)
    {
        List<Message> selected = MessagesListBox.SelectedItems.Cast<Message>().ToList();

        foreach (Message message in selected)
            _appService.RemoveMessage(message, _chat);
    }
}