namespace FakeMessenger.Core.Entities;

public readonly struct Message()
{
    public required User Sender { get; init; }
    public string Text { get; init; } = "";
    public string Type { get; init; } = "text";
    public DateTime DateTime { get; init; } = DateTime.Now;
    public Guid Guid { get; init; } = Guid.CreateVersion7();
}
