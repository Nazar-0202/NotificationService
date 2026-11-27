using NotificationService.Patterns.Strategy;

namespace NotificationService.Patterns.TemplateMethod;

public abstract class NotificationSender
{
    protected readonly IMessageFormatter Formatter;

    protected NotificationSender(IMessageFormatter formatter)
    {
        Formatter = formatter;
    }

    public void Send(string text)
    {
        Console.WriteLine($"\n--- Канал {ChannelName} ---");
        var msg = PrepareMessage(text);
        var ok = Deliver(msg);
        Log(ok);
    }

    protected virtual string PrepareMessage(string text)
        => Formatter.Format(text);

    protected abstract bool Deliver(string message);

    protected virtual void Log(bool success)
        => Console.WriteLine($"[ЖУРНАЛ] Отправка {(success ? "успешна" : "не удалась")}");

    public abstract string ChannelName { get; }
}
