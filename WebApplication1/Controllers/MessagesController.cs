using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.Models;
using PropAi.ViewModels.Messages;

namespace PropAI.Controllers
{
    public class MessagesController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly IMessageService _messageService;
        private readonly INotificationService _notificationService;
        private readonly UserManager<User> _userManager;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public MessagesController(
            IMessageService messageService,
            INotificationService notificationService,
            UserManager<User> userManager)
        {
            _messageService = messageService;
            _notificationService = notificationService;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────
        // GET /Messages/Index
        // Shows inbox — all received messages
        // Any logged in user can access
        // ─────────────────────────────────────────
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var messages = await _messageService.GetInboxAsync(userId);

            var vm = messages.Select(m => new MessageViewModel
            {
                Id = m.Id,
                Content = m.Content,
                SentAt = m.SentAt,
                SenderName = m.Sender.FullName,
                ReceiverId = m.ReceiverId,
                IsMyMessage = false
            }).ToList();

            return View(vm);
        }

        // ─────────────────────────────────────────
        // GET /Messages/Conversation?receiverId=abc
        // Shows full conversation between two users
        // Any logged in user can access
        // ─────────────────────────────────────────
        [Authorize]
        public async Task<IActionResult> Conversation(string receiverId)
        {
            var senderId = _userManager.GetUserId(User);

            var messages = await _messageService.GetConversationAsync(senderId, receiverId);

            var receiver = await _userManager.FindByIdAsync(receiverId);

            if (receiver == null) return NotFound();

            var vm = new ConversationViewModel
            {
                OtherUserId = receiverId,
                OtherUserName = receiver.FullName,
                Messages = messages.Select(m => new MessageViewModel
                {
                    Id = m.Id,
                    Content = m.Content,
                    SentAt = m.SentAt,
                    SenderName = m.Sender.FullName,
                    ReceiverId = m.ReceiverId,
                    IsMyMessage = m.SenderId == senderId
                    // IsMyMessage = true  → message shown on RIGHT side
                    // IsMyMessage = false → message shown on LEFT side
                }).ToList(),
                NewMessage = ""
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Messages/Send
        // Sends a new message + creates a notification
        // Any logged in user can send
        // ─────────────────────────────────────────
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Send(string receiverId, string content)
        {
            var senderId = _userManager.GetUserId(User);

            // Step 1 — Send the message
            await _messageService.SendAsync(senderId, receiverId, content);

            // Step 2 — Send a notification to the receiver
            var sender = await _userManager.FindByIdAsync(senderId);
            await _notificationService.AddAsync(
                receiverId,
                $"New message from {sender.FullName}");
            // This creates a notification in the Notifications table
            // Receiver will see it in their notification bell

            return RedirectToAction("Conversation", new { receiverId = receiverId });
            // After sending → go back to the conversation
            // new { receiverId } passes the receiverId to Conversation action
        }
    }
}