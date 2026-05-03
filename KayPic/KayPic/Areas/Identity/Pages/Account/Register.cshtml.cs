// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using KayPic.Models;
using KayPic.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;

namespace KayPic.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<Persona> _signInManager;
        private readonly UserManager<Persona> _userManager;
        private readonly IUserStore<Persona> _userStore;
        private readonly IUserEmailStore<Persona> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly ApplicationDbContext _dbContext;

        public RegisterModel(
            UserManager<Persona> userManager,
            IUserStore<Persona> userStore,
            SignInManager<Persona> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender,
            ApplicationDbContext dbContext)
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = (IUserEmailStore<Persona>)GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
            _dbContext = dbContext;
        }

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
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            [Required(ErrorMessage = "Le type de compte est obligatoire.")]
            [Display(Name = "Type de compte")]
            public PersonaCategory Category { get; set; }

            [Required(ErrorMessage = "Le courriel est obligatoire.")]
            [EmailAddress(ErrorMessage = "Le format du courriel n'est pas valide.")]
            [Display(Name = "Courriel")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
            [StringLength(100, ErrorMessage = "Le {0} doit contenir au moins {2} et au maximum {1} caractères.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Mot de passe")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirmer le mot de passe")]
            [Compare("Password", ErrorMessage = "Le mot de passe et la confirmation ne correspondent pas.")]
            public string ConfirmPassword { get; set; }

            [Required(ErrorMessage = "Le prénom est obligatoire.")]
            [StringLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères.")]
            [Display(Name = "Prénom")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "Le nom de famille est obligatoire.")]
            [StringLength(50, ErrorMessage = "Le nom de famille ne peut pas dépasser 50 caractères.")]
            [Display(Name = "Nom de famille")]
            public string LastName { get; set; }

            [Phone(ErrorMessage = "Le format du numéro de téléphone n'est pas valide.")]
            [Display(Name = "Téléphone")]
            public string? PhoneNumber { get; set; }

            [DataType(DataType.Date)]
            [Display(Name = "Date de naissance")]
            public DateTime? DateOfBirth { get; set; }

            [StringLength(100, ErrorMessage = "L'adresse ne peut pas dépasser 100 caractères.")]
            [Display(Name = "Adresse")]
            public string? Address { get; set; }

            [StringLength(50, ErrorMessage = "La ville ne peut pas dépasser 50 caractères.")]
            [Display(Name = "Ville")]
            public string? City { get; set; }

            [StringLength(10, ErrorMessage = "Le code postal ne peut pas dépasser 10 caractères.")]
            [Display(Name = "Code postal")]
            [RegularExpression(@"^[A-Za-z]\d[A-Za-z][ -]?\d[A-Za-z]\d$", ErrorMessage = "Le format du code postal canadien n'est pas valide (ex: H1H 1H1).")]
            public string? PostalCode { get; set; }

            [StringLength(50, ErrorMessage = "Le nom du contact d'urgence ne peut pas dépasser 50 caractères.")]
            [Display(Name = "Nom du contact d'urgence")]
            public string? EmergencyContactName { get; set; }

            [Phone(ErrorMessage = "Le format du numéro de téléphone n'est pas valide.")]
            [Display(Name = "Téléphone du contact d'urgence")]
            public string? EmergencyContactPhone { get; set; }

            [Display(Name = "Langue préférée")]
            public string? PreferredLanguage { get; set; }

            // Champs spécifiques pour les joueurs (tuteur légal)
            [StringLength(50)]
            [Display(Name = "Prénom du tuteur")]
            public string? GuardianFirstName { get; set; }

            [StringLength(50)]
            [Display(Name = "Nom du tuteur")]
            public string? GuardianLastName { get; set; }

            [EmailAddress]
            [Display(Name = "Courriel du tuteur")]
            public string? GuardianEmail { get; set; }
        }


        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                var user = new Persona
                {
                    UserName = Input.Email,
                    Email = Input.Email,
                    Category = Input.Category,
                    FirstName = Input.FirstName,
                    LastName = Input.LastName,
                    PhoneNumber = Input.PhoneNumber,
                    DateOfBirth = Input.DateOfBirth,
                    Address = Input.Address,
                    City = Input.City,
                    PostalCode = Input.PostalCode?.ToUpper(),
                    Province = "QC",
                    Country = "Canada",
                    EmergencyContactName = Input.EmergencyContactName,
                    EmergencyContactPhone = Input.EmergencyContactPhone,
                    PreferredLanguage = Input.PreferredLanguage ?? "fr-CA",
                    CreateAt = DateTime.Now
                };

                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User {Email} created a new account with password. Category: {Category}", user.Email, user.Category);

                    // Créer l'entité correspondante selon la catégorie
                    await CreateCategoryEntityAsync(user);

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme);


                    await _emailSender.SendEmailAsync(Input.Email, "Confirmez votre courriel",
                        $"Veuillez confirmer votre compte en <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>cliquant ici</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private async Task CreateCategoryEntityAsync(Persona user)
        {
            try
            {
                switch (user.Category)
                {
                    case PersonaCategory.player:
                        var player = new Player
                        {
                            PersonaId = user.Id,
                            player_fname = Input.FirstName,
                            player_lname = Input.LastName,
                            player_email = Input.Email,
                            player_guardian_fname = Input.GuardianFirstName ?? string.Empty,
                            player_guardian_lname = Input.GuardianLastName ?? string.Empty,
                            player_guardian_email = Input.GuardianEmail ?? string.Empty,
                            created_at = DateTime.Now
                        };
                        _dbContext.Players.Add(player);
                        _logger.LogInformation("Created Player entity for Persona {PersonaId}", user.Id);
                        break;

                    case PersonaCategory.parent:
                        var parent = new Parent
                        {
                            PersonaId = user.Id,
                            parent_fname = Input.FirstName,
                            parent_lname = Input.LastName,
                            parent_email = Input.Email,
                            created_at = DateTime.Now
                        };
                        _dbContext.Parents.Add(parent);
                        _logger.LogInformation("Created Parent entity for Persona {PersonaId}", user.Id);
                        break;

                    case PersonaCategory.teammanager:
                        var teamManager = new TeamManager
                        {
                            PersonaId = user.Id,
                            tm_fname = Input.FirstName,
                            tm_lname = Input.LastName,
                            tm_email = Input.Email,
                            created_at = DateTime.Now
                        };
                        _dbContext.TeamManagers.Add(teamManager);
                        _logger.LogInformation("Created TeamManager entity for Persona {PersonaId}", user.Id);
                        break;
                }

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category entity for Persona {PersonaId}", user.Id);
                throw;
            }
        }

        private IdentityUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<Persona>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(IdentityUser)}'. " +
                    $"Ensure that '{nameof(IdentityUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<Persona> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<Persona>)_userStore;
        }
    }
}
