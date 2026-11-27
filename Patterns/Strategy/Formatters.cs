namespace NotificationService.Patterns.Strategy;

public class PlainFormatter : IMessageFormatter
{
    public string Format(string text) => text;
}

public class HtmlFormatter : IMessageFormatter
{
    public string Format(string text) => $"<p>{text}</p>";
}

public class ShortFormatter : IMessageFormatter
{
    public string Format(string text) =>
        text.Length <= 60 ? text : text.Substring(0, 57) + "...";
}

public class MarkdownFormatter : IMessageFormatter
{
    public string Format(string text) => $"**{text}**";
}
