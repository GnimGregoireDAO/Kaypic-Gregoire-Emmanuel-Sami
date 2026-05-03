// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using KayPic.Data;
using KayPic.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace KayPic.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<Persona> _userManager;
        private readonly SignInManager<Persona> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ConfirmEmailModel> _logger;

        public ConfirmEmailModel(
            UserManager<Persona> userManager, 
            SignInManager<Persona> signInManager,
            ApplicationDbContext context,
            ILogger<ConfirmEmailModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [TempData]
        public string StatusMessage { get; set; }
        
        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound($"Impossible de charger l'utilisateur avec l'ID '{userId}'.");
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await _userManager.ConfirmEmailAsync(user, code);
            
            if (result.Succeeded)
            {
                // ✅ Créer l'entité associée (Player, TeamManager, Parent)
                await CreateAssociatedEntityAsync(user);
                
                StatusMessage = "Merci d'avoir confirmé votre adresse courriel. Vous pouvez maintenant vous connecter.";
                
                // Connecter automatiquement l'utilisateur après confirmation
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToPage("/Account/Manage/Index", new { area = "Identity" });
            }
            else
            {
                StatusMessage = "Erreur lors de la confirmation de votre courriel.";
            }
            
            return Page();
        }

        private async Task CreateAssociatedEntityAsync(Persona user)
        {
            try
            {
                switch (user.Category)
                {
                    case PersonaCategory.player:
                        // ✅ Utiliser Where au lieu de FindAsync (PersonaId est string, player_id est int)
                        var existingPlayer = await _context.Players
                            .FirstOrDefaultAsync(p => p.PersonaId == user.Id);
                        
                        if (existingPlayer == null)
                        {
                            var player = new Player
                            {
                                PersonaId = user.Id,
                                player_fname = user.FirstName ?? "",
                                player_lname = user.LastName ?? "",
                                player_email = user.Email ?? "",
                                player_guardian_fname = user.EmergencyContactName ?? "",
                                player_guardian_lname = "",
                                player_guardian_email = "",
                                created_at = DateTime.Now
                            };
                            _context.Players.Add(player);
                            await _context.SaveChangesAsync();
                            _logger.LogInformation("✅ Player créé pour Persona {PersonaId}", user.Id);
                        }
                        break;

                    case PersonaCategory.parent:
                        var existingParent = await _context.Parents
                            .FirstOrDefaultAsync(p => p.PersonaId == user.Id);
                        
                        if (existingParent == null)
                        {
                            var parent = new Parent
                            {
                                PersonaId = user.Id,
                                parent_fname = user.FirstName ?? "",
                                parent_lname = user.LastName ?? "",
                                parent_email = user.Email ?? "",
                                created_at = DateTime.Now
                            };
                            _context.Parents.Add(parent);
                            await _context.SaveChangesAsync();
                            _logger.LogInformation("✅ Parent créé pour Persona {PersonaId}", user.Id);
                        }
                        break;

                    case PersonaCategory.teammanager:
                        var existingManager = await _context.TeamManagers
                            .FirstOrDefaultAsync(tm => tm.PersonaId == user.Id);
                        
                        if (existingManager == null)
                        {
                            var teamManager = new TeamManager
                            {
                                PersonaId = user.Id,
                                tm_fname = user.FirstName ?? "",
                                tm_lname = user.LastName ?? "",
                                tm_email = user.Email ?? "",
                                created_at = DateTime.Now
                            };
                            _context.TeamManagers.Add(teamManager);
                            await _context.SaveChangesAsync();
                            _logger.LogInformation("✅ TeamManager créé pour Persona {PersonaId}", user.Id);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la création de l'entité associée pour Persona {PersonaId}", user.Id);
            }
        }
    }
}
