namespace OrderCalc.Core.Notifications;

/// <summary>Отправка уведомлений менеджеру (почта, мессенджер и т. п.).</summary>
public interface INotificationSender
{
    void Send(string recipient, string message);
}
