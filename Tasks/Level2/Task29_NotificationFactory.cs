using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 29: Паттерн Фабрика (уведомления).</summary>
[TaskInfo(2, 29, "switch expression, enum")]
public class Task29_NotificationFactory : ITask
{
    /// <inheritdoc/>
    public string Title => "Паттерн Фабрика (уведомления)";

    /// <inheritdoc/>
    public string Description => "Фабрика, создающая уведомления по enum.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "INotification.Send", "Email, Sms, Push", "NotificationFactory.Create(type)", "enum NotificationType" };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (NotificationType type in Enum.GetValues<NotificationType>())
        {
            INotification notification = NotificationFactory.Create(type);
            notification.Send("Привет из практикума!");
        }
    }
}

/// <summary>Тип уведомления.</summary>
public enum NotificationType
{
    /// <summary>Письмо.</summary>
    Email,
    /// <summary>СМС.</summary>
    Sms,
    /// <summary>Пуш.</summary>
    Push
}

/// <summary>Уведомление.</summary>
public interface INotification
{
    /// <summary>Отправляет сообщение.</summary>
    void Send(string message);
}

/// <summary>Уведомление по почте.</summary>
public class EmailNotification : INotification
{
    /// <inheritdoc/>
    public void Send(string message) => Console.WriteLine($"[Email] {message}");
}

/// <summary>Уведомление по СМС.</summary>
public class SmsNotification : INotification
{
    /// <inheritdoc/>
    public void Send(string message) => Console.WriteLine($"[SMS] {message}");
}

/// <summary>Пуш-уведомление.</summary>
public class PushNotification : INotification
{
    /// <inheritdoc/>
    public void Send(string message) => Console.WriteLine($"[Push] {message}");
}

/// <summary>Фабрика уведомлений.</summary>
public static class NotificationFactory
{
    /// <summary>Создаёт уведомление нужного типа.</summary>
    public static INotification Create(NotificationType type) => type switch
    {
        NotificationType.Email => new EmailNotification(),
        NotificationType.Sms => new SmsNotification(),
        NotificationType.Push => new PushNotification(),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип уведомления.")
    };
}
