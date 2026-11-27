namespace NotificationService.Patterns.Strategy;

public interface IMessageFormatter
{
    string Format(string text);
}
