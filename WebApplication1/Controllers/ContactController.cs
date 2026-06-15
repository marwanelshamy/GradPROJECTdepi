using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.Models;
using PropAi.ViewModels.Contact;

namespace PropAi.Controllers
{
    public class ContactController : Controller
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
        public ContactController(
            IMessageService messageService,
            INotificationService notificationService,
            UserManager<User> userManager)
        {
            _messageService = messageService;
            _notificationService = notificationService;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────
        // GET /Contact/Agent
        // Contact agent form
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Agent(string agentId)
        {
            var agent = await _userManager.FindByIdAsync(agentId);

            if (agent == null) return NotFound();

            var vm = new ContactAgentViewModel
            {
                AgentId = agentId,
                AgentName = agent.FullName,
                AgentEmail = agent.Email
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Contact/Agent
        // Send message to agent
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Agent(ContactAgentViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var senderId = _userManager.GetUserId(User);
            var sender = await _userManager.FindByIdAsync(senderId);

            // Step 1 — Send message
            await _messageService.SendAsync(
                senderId,
                vm.AgentId,
                vm.Message);

            // Step 2 — Send notification to agent
            await _notificationService.AddAsync(
                vm.AgentId,
                $"New message from {sender.FullName}: {vm.Message}");

            TempData["Success"] =
                "Your message has been sent successfully!";

            return RedirectToAction("Agent",
                new { agentId = vm.AgentId });
        }

        // ─────────────────────────────────────────
        // GET /Contact/ScheduleViewing
        // Schedule a viewing form
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> ScheduleViewing(
            int propertyId, string agentId)
        {
            var agent = await _userManager.FindByIdAsync(agentId);
            if (agent == null) return NotFound();

            var vm = new ScheduleViewingViewModel
            {
                PropertyId = propertyId,
                AgentId = agentId,
                AgentName = agent.FullName
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Contact/ScheduleViewing
        // Send viewing request to agent
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> ScheduleViewing(
            ScheduleViewingViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var senderId = _userManager.GetUserId(User);
            var sender = await _userManager.FindByIdAsync(senderId);

            // Send viewing request as message
            var message =
                $"Viewing Request for Property #{vm.PropertyId}\n" +
                $"Date: {vm.PreferredDate:dd MMM yyyy}\n" +
                $"Time: {vm.PreferredTime}\n" +
                $"Notes: {vm.Notes}";

            await _messageService.SendAsync(
                senderId,
                vm.AgentId,
                message);

            // Notify agent
            await _notificationService.AddAsync(
                vm.AgentId,
                $"{sender.FullName} requested a viewing for " +
                $"Property #{vm.PropertyId} on " +
                $"{vm.PreferredDate:dd MMM yyyy}");

            TempData["Success"] =
                "Viewing request sent! The agent will contact you soon.";

            return RedirectToAction("Agent",
                new { agentId = vm.AgentId });
        }
    }
}