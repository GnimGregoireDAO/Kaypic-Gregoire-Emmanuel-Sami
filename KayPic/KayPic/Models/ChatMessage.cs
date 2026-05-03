using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KayPic.Models
{
    public class ChatMessage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int message_id { get; set; }

        // Clé étrangère vers TeamSeason
        public int team_season_id { get; set; }
        
        [ForeignKey("team_season_id")]
        public TeamSeason TeamSeason { get; set; }

        // Informations de l'expéditeur
        public string sender_name { get; set; }
        public string sender_email { get; set; }

        // Contenu du message
        public string message_content { get; set; }

        // Date et heure
        public DateTime sent_at { get; set; }
    }
}
