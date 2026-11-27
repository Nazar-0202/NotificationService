using NotificationService.Patterns.Strategy;
using NotificationService.Patterns.TemplateMethod;

namespace NotificationService.Patterns.Channels;

public class EmailSender : NotificationSender
{
    public override string ChannelName => "EMAIL";

    public EmailSender(IMessageFormatter formatter) : base(formatter) { }

    protected override bool Deliver(string message)
    {
        Console.WriteLine($"[EMAIL] Отправка письма: {message}");
        return true;
    }
}
