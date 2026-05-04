namespace Notification_System
{

    interface INotification
    {
        void Send(string message);
    }

    class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email sent: {message}");
        }
    }

    class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS sent: {message}");
        }
    }

    class PushNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Push notification sent: {message}");
        }
    }

    internal class Program
    {
        static void notifyUser(INotification notification)
        {
            notification.Send("System Message");
        }
        static void Main(string[] args)
        {
            INotification notification;
            notification = new EmailNotification();
            notification.Send("Hello via Email!");

            notification = new SmsNotification();
            notification.Send("Hello via SMS!");

            notification = new PushNotification();
            notification.Send("Hello via Push Notification!");

            notifyUser(new EmailNotification());
        }
    }
}
