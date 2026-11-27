using NotificationService.Patterns.Strategy;
using NotificationService.Patterns.TemplateMethod;

namespace NotificationService.Patterns.Channels;

public class SmsSender : NotificationSender
{
    public override string ChannelName => "SMS";

    public SmsSender(IMessageFormatter formatter) : base(formatter) { }

    protected override bool Deliver(string message)
    {
        Console.WriteLine($"[SMS] Отправка сообщения: {message}");
        return message.Length <= 160;
    }
}
