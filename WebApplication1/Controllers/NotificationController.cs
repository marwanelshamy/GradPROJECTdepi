using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.Models;
using PropAi.ViewModels.Notification;

namespace PropAi.Controllers
{
    [Authorize]
    public class NotificationController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly INotificationService _notificationService;
        private readonly UserManager<User> _userManager;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public NotificationController(
            INotificationService notificationService,
            UserManager<User> userManager)
        {
            _notificationService = notificationService;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────
        // GET /Notification/Index
        // Shows all notifications for logged in user
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var notifications = await _notificationService
                .GetByUserIdAsync(userId);

            var vm = notifications.Select(n => new NotificationViewModel
            {
                Id = n.Id,
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            }).ToList();

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Notification/MarkAsRead
        // Mark single notification as read
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _notificationService.MarkAsReadAsync(id);

            return RedirectToAction("Index");
        }

        // ─────────────────────────────────────────
        // POST /Notification/MarkAllAsRead
        // Mark all notifications as read
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = _userManager.GetUserId(User);

            await _notificationService.MarkAllAsReadAsync(userId);

            return RedirectToAction("Index");
        }
    }
}