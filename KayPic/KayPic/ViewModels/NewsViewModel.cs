using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace KayPic.ViewModels
{
    public class NewsViewModel
    {
        public int news_id { get; set; }
        
        [Required(ErrorMessage = "Veuillez sélectionner une équipe")]
        [Display(Name = "Équipe")]
        public int news_ts_id { get; set; }
        
        [Required(ErrorMessage = "Le titre est requis")]
        [StringLength(200, ErrorMessage = "Le titre ne peut pas dépasser 200 caractères")]
        [Display(Name = "Titre")]
        public string news_title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Le corps de la nouvelle est requis")]
        [Display(Name = "Corps de la nouvelle")]
        public string news_body { get; set; } = string.Empty;
        
        [Display(Name = "Catégorie média")]
        public char news_media_category { get; set; } = 'T';
        
        [Url(ErrorMessage = "Veuillez entrer une URL valide")]
        [Display(Name = "URL média (optionnel)")]
        public string? news_url { get; set; }
        
        [Required(ErrorMessage = "La date de début est requise")]
        [Display(Name = "Date de début")]
        public DateTime date_start { get; set; } = DateTime.Now;
        
        [Required(ErrorMessage = "La date de fin est requise")]
        [Display(Name = "Date de fin")]
        public DateTime date_end { get; set; } = DateTime.Now.AddDays(30);
        
        // Pour le dropdown
        public List<SelectListItem>? TeamSeasons { get; set; }
    }
}
