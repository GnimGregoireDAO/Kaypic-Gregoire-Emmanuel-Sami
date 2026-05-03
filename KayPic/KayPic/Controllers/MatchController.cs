using KayPic.Data;
using KayPic.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KayPic.Controllers
{
    [Authorize]
    public class MatchController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Persona> _userManager;

        public MatchController(ApplicationDbContext context, UserManager<Persona> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Liste des matchs
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Forbid();
            }

            // Passer l'utilisateur à la vue pour vérifier sa catégorie
            ViewBag.CurrentUser = user;

            // Récupérer les matchs des équipes de l'utilisateur
            var userTeamIds = await _context.MessagingPersonas
                .Where(mp => mp.mp_email == user.Email && mp.mp_status == Status.active)
                .Select(mp => mp.mp_team_season_id)
                .ToListAsync();

            var matches = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Where(m => userTeamIds.Contains(m.home_team_id) || userTeamIds.Contains(m.away_team_id))
                .OrderByDescending(m => m.match_date)
                .ToListAsync();

            return View(matches);
        }

        // Créer un match (TeamManager seulement)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            // Récupérer toutes les équipes actives
            ViewBag.Teams = await _context.TeamSeasons
                .Where(ts => ts.ts_status == Status.active)
                .ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int homeTeamId, int awayTeamId, DateTime matchDate, string location)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            if (homeTeamId == awayTeamId)
            {
                TempData["Error"] = "Une équipe ne peut pas jouer contre elle-même.";
                return RedirectToAction(nameof(Create));
            }

            var match = new Models.Match
            {
                home_team_id = homeTeamId,
                away_team_id = awayTeamId,
                match_date = matchDate,
                location = location ?? string.Empty,
                status = MatchStatus.scheduled,
                created_at = DateTime.Now
            };

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Match créé avec succès !";
            return RedirectToAction(nameof(Index));
        }

        // Voir détails d'un match
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.CurrentUser = user;

            var match = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .FirstOrDefaultAsync(m => m.match_id == id);

            if (match == null)
            {
                return NotFound();
            }

            return View(match);
        }

        // Modifier un match (TeamManager seulement)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            var match = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .FirstOrDefaultAsync(m => m.match_id == id);

            if (match == null)
            {
                return NotFound();
            }

            ViewBag.Teams = await _context.TeamSeasons
                .Where(ts => ts.ts_status == Status.active)
                .ToListAsync();

            return View(match);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DateTime matchDate, string location, int? homeScore, int? awayScore, MatchStatus status)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            var match = await _context.Matches.FindAsync(id);
            if (match == null)
            {
                return NotFound();
            }

            match.match_date = matchDate;
            match.location = location ?? string.Empty;
            match.home_score = homeScore;
            match.away_score = awayScore;
            match.status = status;

            _context.Matches.Update(match);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Match modifié avec succès !";
            return RedirectToAction(nameof(Details), new { id = id });
        }

        // Supprimer un match (TeamManager seulement)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            var match = await _context.Matches.FindAsync(id);
            if (match == null)
            {
                return NotFound();
            }

            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Match supprimé avec succès !";
            return RedirectToAction(nameof(Index));
        }
    }
}
