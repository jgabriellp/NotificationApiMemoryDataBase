using TesteNotificationApi.Entity;

namespace TesteNotificationApi.Services
{
    public class NotificationService
    {
        private List<Notification> _notifications = new List<Notification>()
        {
            new Notification { Id = 1, Title = "Welcome", Message = "Welcome to our service!", CreatedAt = DateTime.Now, IsRead = false },
            new Notification { Id = 2, Title = "Update", Message = "Your profile has been updated.", CreatedAt = DateTime.Now.AddMinutes(-10), IsRead = false },
            new Notification { Id = 3, Title = "Reminder", Message = "Don't forget to check your messages.", CreatedAt = DateTime.Now.AddHours(-1), IsRead = true }
        };

        public List<Notification> GetAllNotifications()
        {
            return _notifications;
        }

        public Notification GetNotificationById(int id)
        {
            var notificarion = _notifications.FirstOrDefault(n => n.Id == id);

            if (notificarion == null) return null;

            return notificarion;
        }

        public bool MarkAsRead(int id)
        {
            var notification = _notifications.FirstOrDefault(n => n.Id == id);
            if (notification == null) return false;
            notification.IsRead = true;
            return true;
        }

        public Notification CreateNotificarion(string title, string message)
        {
            var newNotification = new Notification
            {
                Id = _notifications.Max(n => n.Id) + 1,
                Title = title,
                Message = message,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            _notifications.Add(newNotification);
            return newNotification;
        }

        public bool DeleteNotification(int id)
        {
            var notification = _notifications.FirstOrDefault(n => n.Id == id);
            if (notification == null) return false;
            _notifications.Remove(notification);
            return true;
        }

        public List<Notification> GetUnreadNotifications()
        {
            return _notifications.Where(n => !n.IsRead).ToList();
        }

        public Notification UpdateNotificarion(int id, string title, string message)
        {
            var notification = _notifications.FirstOrDefault(n => n.Id == id);
            if (notification == null) return null;
            notification.Title = title;
            notification.Message = message;
            return notification;
        }
    }
}
