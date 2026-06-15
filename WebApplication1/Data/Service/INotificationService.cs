using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface INotificationService
    {
        Task<List<Notification>> GetByUserIdAsync(string userId);
        Task<int> GetUnreadCountAsync(string userId);
        Task AddAsync(string userId, string message);
        Task MarkAsReadAsync(int id);
        Task MarkAllAsReadAsync(string userId);
    }
}