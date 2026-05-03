using KayPic.Data;
using KayPic.Models;
using KayPic.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KayPic.Controllers
{
    [Authorize]
    public class NewsController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<Persona> _userManager;

        public NewsController(ApplicationDbContext dbContext, UserManager<Persona> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // Get the current user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            // Get all active MessagingPersona for this user's email
            var userTeamSeasonIds = await _dbContext.MessagingPersonas
                .Where(mp => mp.mp_email == user.Email && mp.mp_status == Status.active)
                .Select(mp => mp.mp_team_season_id)
                .Distinct()
                .ToListAsync();

            // If user doesn't belong to any teams, return empty list
            if (!userTeamSeasonIds.Any())
            {
                return View(new List<News>());
            }

            // Get current date/time for filtering
            var now = DateTime.Now;

            // Get all active news for user's teams within valid date range
            var news = await _dbContext.News
                .Include(n => n.news_ts)
                .Include(n => n.author_mp)
                .Where(n => userTeamSeasonIds.Contains(n.news_ts_id)
                    && n.news_status == Status.active
                    && n.date_start <= now
                    && n.date_end >= now)
                .OrderByDescending(n => n.date_posted)
                .ToListAsync();

            return View(news);
        }

        // GET: News/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            // Get TeamSeasons accessible to this TeamManager via MessagingPersona
            var teamSeasons = await _dbContext.MessagingPersonas
                .Where(mp => mp.mp_email == user.Email 
                    && mp.mp_status == Status.active)
                .Include(mp => mp.mp_team_season)
                .Select(mp => mp.mp_team_season)
                .Distinct()
                .ToListAsync();

            var viewModel = new NewsViewModel
            {
                date_start = DateTime.Now,
                date_end = DateTime.Now.AddDays(30),
                TeamSeasons = teamSeasons.Select(ts => new SelectListItem
                {
                    Value = ts.ts_id.ToString(),
                    Text = ts.ts_name
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: News/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Category != PersonaCategory.teammanager)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                // Get the MessagingPersona for this user and team
                var messagingPersona = await _dbContext.MessagingPersonas
                    .FirstOrDefaultAsync(mp => mp.mp_email == user.Email 
                        && mp.mp_team_season_id == viewModel.news_ts_id
                        && mp.mp_status == Status.active
                        && mp.mp_category == PersonaCategory.teammanager);

                if (messagingPersona == null)
                {
                    ModelState.AddModelError("", "Vous n'êtes pas autorisé à créer une nouvelle pour cette équipe.");
                    await PopulateTeamSeasons(user, viewModel);
                    return View(viewModel);
                }

                var news = new News
                {
                    news_ts_id = viewModel.news_ts_id,
                    news_title = viewModel.news_title,
                    news_body = viewModel.news_body,
                    news_media_category = viewModel.news_media_category,
                    news_url = viewModel.news_url ?? string.Empty,
                    author_mp_id = messagingPersona.mp_id,
                    date_posted = DateTime.Now,
                    date_start = viewModel.date_start,
                    date_end = viewModel.date_end,
                    news_status = Status.active
                };

                _dbContext.News.Add(news);
                await _dbContext.SaveChangesAsync();

                TempData["Success"] = "Nouvelle créée avec succès !";
                return RedirectToAction(nameof(Index));
            }

            await PopulateTeamSeasons(user, viewModel);
            return View(viewModel);
        }

        // GET: News/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Forbid();
            }

            var news = await _dbContext.News
                .Include(n => n.author_mp)
                .Include(n => n.news_ts)
                .FirstOrDefaultAsync(n => n.news_id == id);

            if (news == null)
            {
                return NotFound();
            }

            // Check if user is author or a TeamManager of the same team
            if (!await CanUserModifyNews(user, news))
            {
                return Forbid();
            }

            var viewModel = new NewsViewModel
            {
                news_id = news.news_id,
                news_ts_id = news.news_ts_id,
                news_title = news.news_title,
                news_body = news.news_body,
                news_media_category = news.news_media_category,
                news_url = news.news_url,
                date_start = news.date_start,
                date_end = news.date_end
            };

            await PopulateTeamSeasons(user, viewModel);

            ViewBag.AuthorName = $"{news.author_mp.mp_fname} {news.author_mp.mp_lname}";
            ViewBag.DatePosted = news.date_posted;

            return View(viewModel);
        }

        // POST: News/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NewsViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Forbid();
            }

            if (id != viewModel.news_id)
            {
                return NotFound();
            }

            var news = await _dbContext.News
                .Include(n => n.author_mp)
                .FirstOrDefaultAsync(n => n.news_id == id);

            if (news == null)
            {
                return NotFound();
            }

            // Check if user is author or a TeamManager of the same team
            if (!await CanUserModifyNews(user, news))
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                news.news_ts_id = viewModel.news_ts_id;
                news.news_title = viewModel.news_title;
                news.news_body = viewModel.news_body;
                news.news_media_category = viewModel.news_media_category;
                news.news_url = viewModel.news_url ?? string.Empty;
                news.date_start = viewModel.date_start;
                news.date_end = viewModel.date_end;

                await _dbContext.SaveChangesAsync();

                TempData["Success"] = "Nouvelle modifiée avec succès !";
                return RedirectToAction(nameof(Index));
            }

            await PopulateTeamSeasons(user, viewModel);
            return View(viewModel);
        }

        // GET: News/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Forbid();
            }

            var news = await _dbContext.News
                .Include(n => n.author_mp)
                .Include(n => n.news_ts)
                .FirstOrDefaultAsync(n => n.news_id == id);

            if (news == null)
            {
                return NotFound();
            }

            // Check if user is author or a TeamManager of the same team
            if (!await CanUserModifyNews(user, news))
            {
                return Forbid();
            }

            return View(news);
        }

        // POST: News/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Forbid();
            }

            var news = await _dbContext.News
                .Include(n => n.author_mp)
                .FirstOrDefaultAsync(n => n.news_id == id);

            if (news == null)
            {
                return NotFound();
            }

            // Check if user is author or a TeamManager of the same team
            if (!await CanUserModifyNews(user, news))
            {
                return Forbid();
            }

            // Change status to inactive instead of deleting
            news.news_status = Status.inactive;
            await _dbContext.SaveChangesAsync();

            TempData["Success"] = "Nouvelle supprimée avec succès !";
            return RedirectToAction(nameof(Index));
        }

        // Helper method to populate TeamSeasons
        private async Task PopulateTeamSeasons(Persona user, NewsViewModel viewModel)
        {
            var teamSeasons = await _dbContext.MessagingPersonas
                .Where(mp => mp.mp_email == user.Email 
                    && mp.mp_status == Status.active)
                .Include(mp => mp.mp_team_season)
                .Select(mp => mp.mp_team_season)
                .Distinct()
                .ToListAsync();

            viewModel.TeamSeasons = teamSeasons.Select(ts => new SelectListItem
            {
                Value = ts.ts_id.ToString(),
                Text = ts.ts_name
            }).ToList();
        }

        // Helper method to check if user can modify news
        private async Task<bool> CanUserModifyNews(Persona user, News news)
        {
            var isAuthor = news.author_mp.mp_email == user.Email;
            var isTeamManager = user.Category == PersonaCategory.teammanager && 
                await _dbContext.MessagingPersonas.AnyAsync(mp => 
                    mp.mp_email == user.Email 
                    && mp.mp_team_season_id == news.news_ts_id
                    && mp.mp_status == Status.active
                    && mp.mp_category == PersonaCategory.teammanager);

            return isAuthor || isTeamManager;
        }
    }
}
