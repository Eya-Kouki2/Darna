using Darna.Data;
using Darna.Models;
using Darna.Services;
using Darna.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Darna.Controllers
{
    // Messagerie entre propriétaires et locataires
    [Authorize(Roles = "Owner,Tenant")]
    public class MessagesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notif;

        public MessagesController(ApplicationDbContext context,
                                  UserManager<ApplicationUser> userManager,
                                  INotificationService notif)
        {
            _context = context;
            _userManager = userManager;
            _notif = notif;
        }

        // ---------- MES CONVERSATIONS ----------
        // /Messages
        public async Task<IActionResult> Index()
        {
            var me = _userManager.GetUserId(User)!;

            var messages = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => m.SenderId == me || m.ReceiverId == me)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            // On regroupe par "l'autre personne" de la conversation
            var conversations = messages
                .GroupBy(m => m.SenderId == me ? m.ReceiverId : m.SenderId)
                .Select(g =>
                {
                    var last = g.First(); // le plus récent (liste déjà triée)
                    var other = last.SenderId == me ? last.Receiver : last.Sender;
                    return new ConversationItem
                    {
                        OtherUserId = g.Key,
                        OtherUserName = other?.FullName ?? "Utilisateur",
                        LastMessage = last.Content,
                        LastDate = last.SentAt,
                        UnreadCount = g.Count(m => m.ReceiverId == me && !m.IsRead)
                    };
                })
                .ToList();

            return View(conversations);
        }

        // ---------- NOUVELLE CONVERSATION : choisir un destinataire ----------
        // Un locataire écrit à un propriétaire, et inversement
        public async Task<IActionResult> New()
        {
            var otherRole = User.IsInRole("Tenant") ? "Owner" : "Tenant";
            var users = (await _userManager.GetUsersInRoleAsync(otherRole))
                .Where(u => !u.IsSuspended)
                .OrderBy(u => u.FullName)
                .ToList();

            ViewBag.OtherRole = otherRole == "Owner" ? "propriétaire" : "locataire";
            return View(users);
        }

        // ---------- UNE CONVERSATION ----------
        // /Messages/Conversation/{userId}
        public async Task<IActionResult> Conversation(string id)
        {
            var me = _userManager.GetUserId(User)!;
            var other = await _userManager.FindByIdAsync(id);
            if (other == null || other.Id == me) return NotFound();

            var thread = await _context.Messages
                .Where(m => (m.SenderId == me && m.ReceiverId == id) ||
                            (m.SenderId == id && m.ReceiverId == me))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            // Les messages reçus deviennent "lus"
            foreach (var m in thread.Where(m => m.ReceiverId == me && !m.IsRead))
                m.IsRead = true;
            await _context.SaveChangesAsync();

            ViewBag.Other = other;
            ViewBag.Me = me;
            return View(thread);
        }

        // ---------- ENVOYER UN MESSAGE ----------
        [HttpPost]
        public async Task<IActionResult> Send(string receiverId, string content)
        {
            var me = _userManager.GetUserId(User)!;
            var receiver = await _userManager.FindByIdAsync(receiverId);

            if (receiver == null || receiver.Id == me) return NotFound();

            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Le message est vide.";
                return RedirectToAction("Conversation", new { id = receiverId });
            }

            _context.Messages.Add(new Message
            {
                SenderId = me,
                ReceiverId = receiverId,
                Content = content.Trim()
            });
            await _context.SaveChangesAsync();

            // Notification au destinataire
            var myName = (await _userManager.GetUserAsync(User))?.FullName ?? "Un utilisateur";
            await _notif.NotifyAsync(receiverId, $"Nouveau message de {myName}", $"/Messages/Conversation/{me}");

            return RedirectToAction("Conversation", new { id = receiverId });
        }
    }
}
