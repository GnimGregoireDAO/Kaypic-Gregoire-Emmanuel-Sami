using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KayPic.Models
{
    public class Match
    {
        [Key]
        public int match_id { get; set; }

        // Équipe domicile
        [Required]
        public int home_team_id { get; set; }
        
        [ForeignKey("home_team_id")]
        public TeamSeason? HomeTeam { get; set; }

        // Équipe visiteur
        [Required]
        public int away_team_id { get; set; }
        
        [ForeignKey("away_team_id")]
        public TeamSeason? AwayTeam { get; set; }

        // Date et heure du match
        [Required]
        public DateTime match_date { get; set; }

        // Lieu
        [StringLength(200)]
        public string location { get; set; } = string.Empty;

        // Score (nullable si le match n'est pas encore joué)
        public int? home_score { get; set; }
        public int? away_score { get; set; }

        // Statut du match
        public MatchStatus status { get; set; } = MatchStatus.scheduled;

        // Métadonnées
        public DateTime created_at { get; set; } = DateTime.Now;
    }

    public enum MatchStatus
    {
        scheduled,  // Planifié
        ongoing,    // En cours
        completed,  // Terminé
        cancelled   // Annulé
    }
}
