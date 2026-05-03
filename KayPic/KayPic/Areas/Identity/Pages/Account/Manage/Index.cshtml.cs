// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using KayPic.Models;
using KayPic.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace KayPic.Areas.Identity.Pages.Account.Manage
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<Persona> _userManager;
        private readonly SignInManager<Persona> _signInManager;
        private readonly ApplicationDbContext _dbContext;

        public IndexModel(
            UserManager<Persona> userManager,
            SignInManager<Persona> signInManager,
            ApplicationDbContext dbContext)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _dbContext = dbContext;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string Username { get; set; }

        public PersonaCategory Category { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [TempData]
        public string StatusMessage { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            [Phone]
            [Display(Name = "Numéro de téléphone")]
            public string PhoneNumber { get; set; }

            [StringLength(50)]
            [Display(Name = "Prénom")]
            public string FirstName { get; set; }

            [StringLength(50)]
            [Display(Name = "Nom de famille")]
            public string LastName { get; set; }

            [DataType(DataType.Date)]
            [Display(Name = "Date de naissance")]
            public DateTime? DateOfBirth { get; set; }

            [StringLength(100)]
            [Display(Name = "Adresse")]
            public string Address { get; set; }

            [StringLength(50)]
            [Display(Name = "Ville")]
            public string City { get; set; }

            [StringLength(10)]
            [Display(Name = "Code postal")]
            public string PostalCode { get; set; }

            [StringLength(50)]
            [Display(Name = "Nom du contact d'urgence")]
            public string EmergencyContactName { get; set; }

            [Phone]
            [Display(Name = "Téléphone du contact d'urgence")]
            public string EmergencyContactPhone { get; set; }

            [Display(Name = "Langue préférée")]
            public string PreferredLanguage { get; set; }
        }

        private async Task LoadAsync(Persona user)
        {
            var userName = await _userManager.GetUserNameAsync(user);
            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);

            Username = userName;
            Category = user.Category;

            Input = new InputModel
            {
                PhoneNumber = phoneNumber,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                City = user.City,
                PostalCode = user.PostalCode,
                EmergencyContactName = user.EmergencyContactName,
                EmergencyContactPhone = user.EmergencyContactPhone,
                PreferredLanguage = user.PreferredLanguage
            };
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            if (!ModelState.IsValid)
            {
                await LoadAsync(user);
                return Page();
            }

            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);
            if (Input.PhoneNumber != phoneNumber)
            {
                var setPhoneResult = await _userManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
                if (!setPhoneResult.Succeeded)
                {
                    StatusMessage = "Erreur inattendue lors de la modification du numéro de téléphone.";
                    return RedirectToPage();
                }
            }

            // Mettre à jour les autres champs
            bool hasChanges = false;

            if (user.FirstName != Input.FirstName)
            {
                user.FirstName = Input.FirstName;
                hasChanges = true;
            }

            if (user.LastName != Input.LastName)
            {
                user.LastName = Input.LastName;
                hasChanges = true;
            }

            if (user.DateOfBirth != Input.DateOfBirth)
            {
                user.DateOfBirth = Input.DateOfBirth;
                hasChanges = true;
            }

            if (user.Address != Input.Address)
            {
                user.Address = Input.Address;
                hasChanges = true;
            }

            if (user.City != Input.City)
            {
                user.City = Input.City;
                hasChanges = true;
            }

            if (user.PostalCode != Input.PostalCode)
            {
                user.PostalCode = Input.PostalCode?.ToUpper();
                hasChanges = true;
            }

            if (user.EmergencyContactName != Input.EmergencyContactName)
            {
                user.EmergencyContactName = Input.EmergencyContactName;
                hasChanges = true;
            }

            if (user.EmergencyContactPhone != Input.EmergencyContactPhone)
            {
                user.EmergencyContactPhone = Input.EmergencyContactPhone;
                hasChanges = true;
            }

            if (user.PreferredLanguage != Input.PreferredLanguage)
            {
                user.PreferredLanguage = Input.PreferredLanguage;
                hasChanges = true;
            }

            if (hasChanges)
            {
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    StatusMessage = "Erreur inattendue lors de la mise à jour du profil.";
                    return RedirectToPage();
                }

                // Mettre à jour également les tables Player/Parent/TeamManager
                await UpdateCategoryEntityAsync(user);
            }

            await _signInManager.RefreshSignInAsync(user);
            StatusMessage = "Votre profil a été mis à jour avec succès.";
            return RedirectToPage();
        }

        private async Task UpdateCategoryEntityAsync(Persona user)
        {
            try
            {
                switch (user.Category)
                {
                    case PersonaCategory.player:
                        var player = await _dbContext.Players
                            .FirstOrDefaultAsync(p => p.PersonaId == user.Id);
                        if (player != null)
                        {
                            player.player_fname = user.FirstName;
                            player.player_lname = user.LastName;
                            player.player_email = user.Email;
                            _dbContext.Players.Update(player);
                        }
                        break;

                    case PersonaCategory.parent:
                        var parent = await _dbContext.Parents
                            .FirstOrDefaultAsync(p => p.PersonaId == user.Id);
                        if (parent != null)
                        {
                            parent.parent_fname = user.FirstName;
                            parent.parent_lname = user.LastName;
                            parent.parent_email = user.Email;
                            _dbContext.Parents.Update(parent);
                        }
                        break;

                    case PersonaCategory.teammanager:
                        var teamManager = await _dbContext.TeamManagers
                            .FirstOrDefaultAsync(tm => tm.PersonaId == user.Id);
                        if (teamManager != null)
                        {
                            teamManager.tm_fname = user.FirstName;
                            teamManager.tm_lname = user.LastName;
                            teamManager.tm_email = user.Email;
                            _dbContext.TeamManagers.Update(teamManager);
                        }
                        break;
                }

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log l'erreur mais ne pas bloquer la mise à jour du profil
                // L'utilisateur verra quand même le message de succès
                Console.WriteLine($"Erreur lors de la mise à jour de l'entité catégorie: {ex.Message}");
            }
        }
    }
}

