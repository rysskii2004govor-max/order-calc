using OrderCalc.Core.Notifications;

namespace OrderCalc.App;

/// <summary>Уведомления в консоль (вместо реального SMTP).</summary>
public sealed class ConsoleNotificationSender : INotificationSender
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"[уведомление -> {recipient}] {message}");
}
