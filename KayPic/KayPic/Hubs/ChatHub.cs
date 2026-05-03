using KayPic.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace KayPic.Hubs
{
    public class ChatHub : Hub<IChatHubClient>
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddUserToGroup(string chatKey)
        {
            // Vérifier si la TeamSeason existe
            var teamSeason = await _context.TeamSeasons
                .FirstOrDefaultAsync(ts => ts.ts_chat_key == chatKey);

            if (teamSeason == null)
            {
                await Clients.Caller.Notify($"Le groupe avec la clé {chatKey} n'existe pas.");
                return;
            }

            // Ajouter l'utilisateur au groupe SignalR
            await Groups.AddToGroupAsync(Context.ConnectionId, chatKey);

            // Notifier l'utilisateur
            await Clients.Caller.Notify($"Vous avez rejoint le groupe {teamSeason.ts_name} ({chatKey})");

            // Notifier les autres membres
            await Clients.OthersInGroup(chatKey).ReceiveMessage($"<i class='bi bi-megaphone-fill'></i> Un utilisateur a rejoint le chat");
        }

        public async Task SendToGroup(string chatKey, string message)
        {
            // Vérifier si la TeamSeason existe
            var teamSeason = await _context.TeamSeasons
                .FirstOrDefaultAsync(ts => ts.ts_chat_key == chatKey);

            if (teamSeason == null)
            {
                await Clients.Caller.Notify($"Le groupe avec la clé {chatKey} n'existe pas.");
                return;
            }

            // Récupérer l'email de l'utilisateur connecté
            var userEmail = Context.User?.Identity?.Name ?? "unknown";

            // Récupérer le nom actuel de l'utilisateur depuis la base de données
            var currentUser = await _context.Users
                .Where(u => u.Email == userEmail)
                .Select(u => new { u.FirstName, u.LastName })
                .FirstOrDefaultAsync();

            string currentName = currentUser != null 
                ? $"{currentUser.FirstName} {currentUser.LastName}" 
                : "Anonyme";

            // Parser le message pour extraire le contenu (sans le nom envoyé par le client)
            var messageParts = message.Split(" : ", 2);
            string content = messageParts.Length > 1 ? messageParts[1] : message;

            // Sauvegarder le message dans la base de données avec le nom actuel
            var chatMessage = new Models.ChatMessage
            {
                team_season_id = teamSeason.ts_id,
                sender_name = currentName, // Sauvegarde du nom actuel (pour audit/historique)
                sender_email = userEmail,
                message_content = content,
                sent_at = DateTime.Now
            };

            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();

            // Envoyer le message formaté avec le nom actuel à tous les membres du groupe
            var formattedMessage = $"{currentName} : {content}";
            await Clients.Group(chatKey).ReceiveMessage(formattedMessage);
        }

        public async Task RemoveUserFromGroup(string chatKey)
        {
            // Vérifier si la TeamSeason existe
            var teamSeason = await _context.TeamSeasons
                .FirstOrDefaultAsync(ts => ts.ts_chat_key == chatKey);

            if (teamSeason == null)
            {
                await Clients.Caller.Notify($"Le groupe avec la clé {chatKey} n'existe pas.");
                return;
            }

            // Retirer l'utilisateur du groupe SignalR
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatKey);

            // Notifier l'utilisateur
            await Clients.Caller.Notify($"Vous avez quitté le groupe {teamSeason.ts_name}");

            // Notifier les autres membres
            await Clients.OthersInGroup(chatKey).ReceiveMessage($"<i class='bi bi-megaphone-fill'></i> Un utilisateur a quitté le chat");
        }

        // Obtenir la liste des membres depuis la base de données
        public async Task GetGroupMembers(string chatKey)
        {
            var teamSeason = await _context.TeamSeasons
                .FirstOrDefaultAsync(ts => ts.ts_chat_key == chatKey);

            if (teamSeason == null)
            {
                await Clients.Caller.Notify($"Le groupe {chatKey} n'existe pas.");
                return;
            }

            // Récupérer les membres depuis MessagingPersonas
            var members = await _context.MessagingPersonas
                .Where(mp => mp.mp_team_season_id == teamSeason.ts_id && mp.mp_status == Models.Status.active)
                .Select(mp => $"{mp.mp_fname} {mp.mp_lname} ({mp.mp_email})")
                .ToListAsync();

            // Envoyer la liste au client
            await Clients.Caller.Notify($"Membres de {teamSeason.ts_name}: {string.Join(", ", members)}");
        }

        // Charger l'historique des messages
        public async Task LoadMessageHistory(string chatKey)
        {
            var teamSeason = await _context.TeamSeasons
                .FirstOrDefaultAsync(ts => ts.ts_chat_key == chatKey);

            if (teamSeason == null)
            {
                await Clients.Caller.Notify($"Le groupe {chatKey} n'existe pas.");
                return;
            }

            // Récupérer les 100 derniers messages avec le nom actuel de l'utilisateur
            var messages = await _context.ChatMessages
                .Where(cm => cm.team_season_id == teamSeason.ts_id)
                .OrderByDescending(cm => cm.sent_at)
                .Take(100)
                .OrderBy(cm => cm.sent_at)
                .Select(cm => new
                {
                    cm.sender_email,
                    cm.message_content,
                    cm.sent_at
                })
                .ToListAsync();

            // Pour chaque message, récupérer le nom actuel de l'utilisateur
            foreach (var msg in messages)
            {
                // Chercher l'utilisateur actuel par email
                var currentUser = await _context.Users
                    .Where(u => u.Email == msg.sender_email)
                    .Select(u => new { u.FirstName, u.LastName })
                    .FirstOrDefaultAsync();

                // Utiliser le nom actuel ou "Utilisateur supprimé" si l'utilisateur n'existe plus
                string currentName = currentUser != null 
                    ? $"{currentUser.FirstName} {currentUser.LastName}" 
                    : "Utilisateur supprimé";

                // Format: "Nom : Message|||DateISO"
                var formattedMessage = $"{currentName} : {msg.message_content}|||{msg.sent_at:O}";
                await Clients.Caller.ReceiveMessage(formattedMessage);
            }

            if (messages.Count > 0)
            {
                await Clients.Caller.Notify($"✅ {messages.Count} messages chargés depuis l'historique");
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Nettoyage automatique quand un utilisateur se déconnecte
            await base.OnDisconnectedAsync(exception);
        }
    }
}
