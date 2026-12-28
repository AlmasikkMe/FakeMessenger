using System.ComponentModel;

namespace FakeMessenger.Core.Entities;

public struct Message(User sender)
{
    public User Sender = sender;
    public string Text = "";
    public string Type = "text";
    public DateTime DateTime = DateTime.Now;
    public Guid Guid = Guid.CreateVersion7();
}