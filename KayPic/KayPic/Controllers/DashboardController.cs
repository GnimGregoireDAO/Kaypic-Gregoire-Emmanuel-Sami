using KayPic.Data;
using KayPic.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KayPic.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<Persona> _userManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(
            UserManager<Persona> userManager,
            ApplicationDbContext dbContext,
            ILogger<DashboardController> logger)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            // Rediriger vers le dashboard approprié selon la catégorie
            return user.Category switch
            {
                PersonaCategory.player => RedirectToAction(nameof(Player)),
                PersonaCategory.parent => RedirectToAction(nameof(Parent)),
                PersonaCategory.teammanager => RedirectToAction(nameof(TeamManager)),
                _ => RedirectToAction("Index", "Home")
            };
        }

        public async Task<IActionResult> Player()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.player)
            {
                return Forbid();
            }

            // Récupérer l'entité Player associée
            var player = await _dbContext.Players
                .Include(p => p.Persona)
                .FirstOrDefaultAsync(p => p.PersonaId == user.Id);

            if (player == null)
            {
                _logger.LogWarning("Player entity not found for Persona {PersonaId}", user.Id);
                return NotFound("Profil joueur non trouvé. Veuillez contacter l'administrateur.");
            }

            // Charger les équipes dont le joueur est membre
            var teamIds = await _dbContext.MessagingPersonas
                .Where(mp => mp.mp_email == user.Email && mp.mp_status == Status.active)
                .Select(mp => mp.mp_team_season_id)
                .Distinct()
                .ToListAsync();

            var teams = await _dbContext.TeamSeasons
                .Where(t => teamIds.Contains(t.ts_id))
                .ToListAsync();

            // Charger les prochains matchs des équipes du joueur
            var upcomingMatches = await _dbContext.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Where(m => (teamIds.Contains(m.home_team_id) || teamIds.Contains(m.away_team_id)) 
                         && m.match_date >= DateTime.Now
                         && m.status == MatchStatus.scheduled)
                .OrderBy(m => m.match_date)
                .Take(5)
                .ToListAsync();

            var viewModel = new PlayerDashboardViewModel
            {
                Player = player,
                Persona = user,
                Teams = teams,
                UpcomingMatches = upcomingMatches,
                RecentNews = await _dbContext.News
                    .OrderByDescending(n => n.date_posted)
                    .Take(5)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Parent()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.parent)
            {
                return Forbid();
            }

            // Récupérer l'entité Parent associée
            var parent = await _dbContext.Parents
                .Include(p => p.Persona)
                .FirstOrDefaultAsync(p => p.PersonaId == user.Id);

            if (parent == null)
            {
                _logger.LogWarning("Parent entity not found for Persona {PersonaId}", user.Id);
                return NotFound("Profil parent non trouvé. Veuillez contacter l'administrateur.");
            }

            // Charger les équipes dont le parent est membre
            var teamIds = await _dbContext.MessagingPersonas
                .Where(mp => mp.mp_email == user.Email && mp.mp_status == Status.active)
                .Select(mp => mp.mp_team_season_id)
                .Distinct()
                .ToListAsync();

            var teams = await _dbContext.TeamSeasons
                .Where(t => teamIds.Contains(t.ts_id))
                .ToListAsync();

            var viewModel = new ParentDashboardViewModel
            {
                Parent = parent,
                Persona = user,
                Children = new List<Models.Player>(), // À implémenter - lien entre Parent et Player
                Teams = teams,
                UpcomingEvents = new List<Event>(), // À implémenter
                RecentNews = await _dbContext.News
                    .OrderByDescending(n => n.date_posted)
                    .Take(5)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> TeamManager()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            // Récupérer l'entité TeamManager associée
            var teamManager = await _dbContext.TeamManagers
                .Include(tm => tm.Persona)
                .FirstOrDefaultAsync(tm => tm.PersonaId == user.Id);

            if (teamManager == null)
            {
                _logger.LogWarning("TeamManager entity not found for Persona {PersonaId}", user.Id);
                return NotFound("Profil gestionnaire non trouvé. Veuillez contacter l'administrateur.");
            }

            var viewModel = new TeamManagerDashboardViewModel
            {
                TeamManager = teamManager,
                Persona = user,
                // ? SÉCURISÉ : Afficher UNIQUEMENT les équipes gérées par CE manager
                ManagedTeams = await _dbContext.TeamSeasons
                    .Where(ts => ts.manager_id == teamManager.tm_id && ts.ts_status == Status.active)
                    .OrderByDescending(ts => ts.created_at)
                    .ToListAsync(),
                PendingActions = new List<PendingAction>(),
                RecentNews = await _dbContext.News
                    .OrderByDescending(n => n.date_posted)
                    .Take(5)
                    .ToListAsync()
            };

            return View(viewModel);
        }
    }

    // ViewModels pour les dashboards
    public class PlayerDashboardViewModel
    {
        public Models.Player Player { get; set; } = default!;
        public Persona Persona { get; set; } = default!;
        public List<TeamSeason> Teams { get; set; } = new();
        public List<Models.Match> UpcomingMatches { get; set; } = new();
        public List<News> RecentNews { get; set; } = new();
    }

    public class ParentDashboardViewModel
    {
        public Models.Parent Parent { get; set; } = default!;
        public Persona Persona { get; set; } = default!;
        public List<Models.Player> Children { get; set; } = new();
        public List<TeamSeason> Teams { get; set; } = new();
        public List<Event> UpcomingEvents { get; set; } = new();
        public List<News> RecentNews { get; set; } = new();
    }

    public class TeamManagerDashboardViewModel
    {
        public Models.TeamManager TeamManager { get; set; } = default!;
        public Persona Persona { get; set; } = default!;
        public List<TeamSeason> ManagedTeams { get; set; } = new();
        public List<PendingAction> PendingActions { get; set; } = new();
        public List<News> RecentNews { get; set; } = new();
    }

    // Classes temporaires pour les données à implémenter
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class PendingAction
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
    }
}
