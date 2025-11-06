namespace School.Notification.Helper
{
    public class PushNotificationMessage
    {
        public List<string>? DeviceToken { get; set; } = new List<string>();
        public string? Title { get; set; }
        public string? Body { get; set; }
        public string? Topic { get; set; }
    }
}
