namespace NotificationService.Models;

public class Notification
{
    public string Text { get; }
    public DateTime CreatedAt { get; }

    public Notification(string text)
    {
        Text = text;
        CreatedAt = DateTime.Now;
    }
}
