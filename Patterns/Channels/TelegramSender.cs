using NotificationService.Patterns.Strategy;
using NotificationService.Patterns.TemplateMethod;

namespace NotificationService.Patterns.Channels;

public class TelegramSender : NotificationSender
{
    public override string ChannelName => "TELEGRAM";

    public TelegramSender(IMessageFormatter formatter) : base(formatter) { }

    protected override bool Deliver(string message)
    {
        Console.WriteLine($"[TELEGRAM] Отправка через Bot API: {message}");
        return true;
    }

    protected override void Log(bool success)
        => Console.WriteLine($"[ЖУРНАЛ TELEGRAM] {DateTime.Now:HH:mm:ss} — {(success ? "OK" : "ОШИБКА")}");
}
