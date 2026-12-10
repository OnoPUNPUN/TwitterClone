using TwitterClone.Domain.Entities;

var notifications = new List<Notification>()
{
    new LikeNotification(Guid.NewGuid()),
    new CommentNotification(Guid.NewGuid(), Guid.NewGuid()),
    new FriendRequestNotification(Guid.NewGuid()),
    new SystemNotification("Update"),
};

foreach (var notification in notifications)
{
    Console.WriteLine(notification.GetMessage());
}