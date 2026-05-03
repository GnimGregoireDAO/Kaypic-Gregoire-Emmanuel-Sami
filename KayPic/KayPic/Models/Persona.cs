using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis;

namespace KayPic.Models
{
    public class Persona : IdentityUser
    {
        // Informations personnelles de base
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        
        // Catégorie du persona (Player, Parent, TeamManager)
        public PersonaCategory Category { get; set; }
        
        // Date de naissance (important pour les ligues sportives - vérifier l'âge)
        public DateTime? DateOfBirth { get; set; }
        
        // Adresse (optionnelle mais utile pour l'organisation d'événements)
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Province { get; set; }
        public string? Country { get; set; }
        
        // Contact d'urgence (important pour les activités sportives)
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        
        // Préférences
        public string? PreferredLanguage { get; set; } // "fr-CA" ou "en-CA"
        
        // Métadonnées
        public DateTime CreateAt { get; set; } = DateTime.Now;
        public Location? Location { get; set; }
    }
}
