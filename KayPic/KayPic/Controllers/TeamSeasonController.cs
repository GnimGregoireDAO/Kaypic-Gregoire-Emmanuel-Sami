using KayPic.Data;
using KayPic.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KayPic.Controllers
{
    [Authorize]
    public class TeamSeasonController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Persona> _userManager;

        public TeamSeasonController(ApplicationDbContext context, UserManager<Persona> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Liste des équipes (pour tous les utilisateurs)
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Forbid();
            }

            List<TeamSeason> teams;

            // Si TeamManager : voir UNIQUEMENT SES équipes
            if (user.Category == PersonaCategory.teammanager)
            {
                var teamManager = await _context.TeamManagers
                    .FirstOrDefaultAsync(tm => tm.PersonaId == user.Id);
                
                if (teamManager == null)
                {
                    return NotFound("Profil gestionnaire non trouvé.");
                }

                // ? SÉCURISÉ : Afficher uniquement les équipes de CE manager
                teams = await _context.TeamSeasons
                    .Where(t => t.manager_id == teamManager.tm_id && t.ts_status == Status.active)
                    .OrderByDescending(t => t.created_at)
                    .ToListAsync();
            }
            else
            {
                // Si Player/Parent : voir seulement les équipes dont ils sont membres
                var teamIds = await _context.MessagingPersonas
                    .Where(mp => mp.mp_email == user.Email && mp.mp_status == Status.active)
                    .Select(mp => mp.mp_team_season_id)
                    .Distinct()
                    .ToListAsync();

                teams = await _context.TeamSeasons
                    .Where(t => teamIds.Contains(t.ts_id))
                    .OrderByDescending(t => t.created_at)
                    .ToListAsync();
            }

            return View(teams);
        }

        // Formulaire de création (TeamManager seulement)
        [HttpGet]
        public IActionResult Create()
        {
            var user = _userManager.GetUserAsync(User).Result;
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            return View();
        }

        // Créer une équipe (TeamManager seulement)
        [HttpPost]
        public async Task<IActionResult> Create(string teamName, OrganizationType organizationType, string? description)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            // Récupérer l'entité TeamManager
            var teamManager = await _context.TeamManagers
                .FirstOrDefaultAsync(tm => tm.PersonaId == user.Id);
            
            if (teamManager == null)
            {
                TempData["Error"] = "Profil gestionnaire non trouvé.";
                return RedirectToAction(nameof(Index));
            }

            // Générer une clé unique pour le chat
            string chatKey = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

            var teamSeason = new TeamSeason
            {
                ts_name = teamName,
                ts_chat_key = chatKey,
                ts_status = Status.active,
                created_at = DateTime.Now,
                organization_type = organizationType,
                manager_id = teamManager.tm_id, // ? Assigner le manager actuel
                description = description
            };

            _context.TeamSeasons.Add(teamSeason);
            await _context.SaveChangesAsync();

            // Auto-ajouter le manager comme membre de l'équipe
            var managerMember = new MessagingPersona
            {
                mp_team_season_id = teamSeason.ts_id,
                mp_fname = user.FirstName ?? "",
                mp_lname = user.LastName ?? "",
                mp_email = user.Email ?? "",
                mp_category = PersonaCategory.teammanager,
                mp_status = Status.active,
                created_at = DateTime.Now
            };

            _context.MessagingPersonas.Add(managerMember);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Équipe '{teamName}' créée avec succès ! Clé de chat : {chatKey}. Vous avez été automatiquement ajouté comme membre.";
            return RedirectToAction(nameof(Index));
        }

        // Gérer les membres d'une équipe
        [HttpGet]
        public async Task<IActionResult> Members(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Forbid();
            }

            var teamSeason = await _context.TeamSeasons
                .Include(ts => ts.Manager)
                .FirstOrDefaultAsync(t => t.ts_id == id);

            if (teamSeason == null)
            {
                return NotFound();
            }

            // ? SÉCURISÉ : Vérifier que le manager actuel est le propriétaire
            if (user.Category == PersonaCategory.teammanager)
            {
                var teamManager = await _context.TeamManagers
                    .FirstOrDefaultAsync(tm => tm.PersonaId == user.Id);
                
                if (teamManager == null || teamSeason.manager_id != teamManager.tm_id)
                {
                    TempData["Error"] = "Vous n'avez pas l'autorisation de gérer les membres de cette équipe.";
                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                TempData["Error"] = "Seuls les gestionnaires peuvent gérer les membres.";
                return RedirectToAction(nameof(Index));
            }

            // Récupérer les membres actuels
            var members = await _context.MessagingPersonas
                .Where(mp => mp.mp_team_season_id == id)
                .ToListAsync();

            ViewBag.TeamSeason = teamSeason;
            return View(members);
        }

        // Ajouter un membre
        [HttpPost]
        public async Task<IActionResult> AddMember(int teamSeasonId, string firstName, string lastName, string email, PersonaCategory category)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            // Vérifier que l'équipe existe et appartient au manager
            var teamSeason = await _context.TeamSeasons.FindAsync(teamSeasonId);
            if (teamSeason == null)
            {
                TempData["Error"] = "Équipe introuvable.";
                return RedirectToAction(nameof(Index));
            }

            var teamManager = await _context.TeamManagers
                .FirstOrDefaultAsync(tm => tm.PersonaId == user.Id);
            
            // ? SÉCURISÉ : Vérifier la propriété
            if (teamManager == null || teamSeason.manager_id != teamManager.tm_id)
            {
                TempData["Error"] = "Vous n'avez pas l'autorisation d'ajouter des membres à cette équipe.";
                return RedirectToAction(nameof(Index));
            }

            // Vérifier si l'email existe déjà dans cette équipe
            var existingMember = await _context.MessagingPersonas
                .FirstOrDefaultAsync(mp => mp.mp_team_season_id == teamSeasonId && mp.mp_email == email);
            
            if (existingMember != null)
            {
                TempData["Error"] = $"Un membre avec l'email {email} existe déjà dans cette équipe.";
                return RedirectToAction(nameof(Members), new { id = teamSeasonId });
            }

            var member = new MessagingPersona
            {
                mp_team_season_id = teamSeasonId,
                mp_fname = firstName,
                mp_lname = lastName,
                mp_email = email,
                mp_category = category,
                mp_status = Status.active,
                created_at = DateTime.Now
            };

            _context.MessagingPersonas.Add(member);
            
            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Membre {firstName} {lastName} ajouté avec succès !";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur lors de l'ajout du membre : {ex.Message}";
            }

            return RedirectToAction(nameof(Members), new { id = teamSeasonId });
        }

        // Supprimer un membre
        [HttpPost]
        public async Task<IActionResult> RemoveMember(int memberId, int teamSeasonId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            // Vérifier que l'équipe appartient au manager
            var teamSeason = await _context.TeamSeasons.FindAsync(teamSeasonId);
            if (teamSeason == null)
            {
                TempData["Error"] = "Équipe introuvable.";
                return RedirectToAction(nameof(Index));
            }

            var teamManager = await _context.TeamManagers
                .FirstOrDefaultAsync(tm => tm.PersonaId == user.Id);
            
            // ? SÉCURISÉ : Vérifier la propriété
            if (teamManager == null || teamSeason.manager_id != teamManager.tm_id)
            {
                TempData["Error"] = "Vous n'avez pas l'autorisation de retirer des membres de cette équipe.";
                return RedirectToAction(nameof(Index));
            }

            var member = await _context.MessagingPersonas.FindAsync(memberId);
            if (member != null)
            {
                _context.MessagingPersonas.Remove(member);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Membre retiré avec succès !";
            }

            return RedirectToAction(nameof(Members), new { id = teamSeasonId });
        }

        // Page de chat pour une équipe
        [HttpGet]
        public async Task<IActionResult> Chat(int id)
        {
            var teamSeason = await _context.TeamSeasons
                .FirstOrDefaultAsync(t => t.ts_id == id);

            if (teamSeason == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            
            // Vérifier si l'utilisateur est membre de cette équipe (sauf TeamManager)
            if (user.Category != PersonaCategory.teammanager)
            {
                var isMember = await _context.MessagingPersonas
                    .AnyAsync(mp => mp.mp_team_season_id == id 
                                 && mp.mp_email == user.Email 
                                 && mp.mp_status == Status.active);
                
                if (!isMember)
                {
                    TempData["Error"] = "Vous n'êtes pas membre de cette équipe.";
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.CurrentUser = user;
            
            return View(teamSeason);
        }
    }
}
