using NotificationService.Patterns.TemplateMethod;

namespace NotificationService.Services;

public class NotificationService
{
    private readonly List<NotificationSender> _senders = new();

    public void RegisterSender(NotificationSender sender)
        => _senders.Add(sender);

    public void Broadcast(string text)
    {
        Console.WriteLine($"\n===== Рассылка: \"{text}\" =====");
        foreach (var sender in _senders)
            sender.Send(text);
    }
}
