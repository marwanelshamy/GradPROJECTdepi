using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface IMessageService
    {
        Task<List<Message>> GetConversationAsync(string senderId, string receiverId);
        Task<List<Message>> GetInboxAsync(string userId);
        Task SendAsync(string senderId, string receiverId, string content);
    }
}
