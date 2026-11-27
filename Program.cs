using NotificationService.Patterns.Channels;
using NotificationService.Patterns.Strategy;

var service = new NotificationService.Services.NotificationService();

Console.WriteLine("### 1) Одно уведомление — разные каналы ###");
service.RegisterSender(new EmailSender(new HtmlFormatter()));
service.RegisterSender(new SmsSender(new ShortFormatter()));
service.RegisterSender(new PushSender(new PlainFormatter()));
service.Broadcast("Ваш заказ готов и передан в доставку");

Console.WriteLine("\n### 2) Добавлен новый канал: Telegram ###");
service.RegisterSender(new TelegramSender(new MarkdownFormatter()));
service.Broadcast("Ваш заказ готов и передан в доставку");

Console.WriteLine("\n### 3) Формат изменён во время работы ###");
new EmailSender(new HtmlFormatter()).Send("Первый формат: HTML");
new EmailSender(new MarkdownFormatter()).Send("Второй формат: Markdown");
