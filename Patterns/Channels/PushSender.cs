using NotificationService.Patterns.Strategy;
using NotificationService.Patterns.TemplateMethod;

namespace NotificationService.Patterns.Channels;

public class PushSender : NotificationSender
{
    public override string ChannelName => "PUSH";

    public PushSender(IMessageFormatter formatter) : base(formatter) { }

    protected override bool Deliver(string message)
    {
        Console.WriteLine($"[PUSH] Отправка уведомления: {message}");
        return true;
    }
}
