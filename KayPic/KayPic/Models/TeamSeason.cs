using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace KayPic.Models
{
    public class TeamSeason
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ts_id { get; set; }
        
        public Status ts_status { get; set; }
        
        public string ts_chat_key { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string ts_name { get; set; } = string.Empty;
        
        public DateTime created_at { get; set; }
        
        /// <summary>
        /// Type d'organisation (Club sportif, Organisation communautaire, etc.)
        /// </summary>
        public OrganizationType organization_type { get; set; } = OrganizationType.SportsClub;
        
        /// <summary>
        /// ID du TeamManager qui a créé/gère cette équipe
        /// </summary>
        public int? manager_id { get; set; }
        
        /// <summary>
        /// Navigation vers le TeamManager propriétaire
        /// </summary>
        [ForeignKey("manager_id")]
        public TeamManager? Manager { get; set; }
        
        /// <summary>
        /// Description optionnelle de l'équipe/groupe
        /// </summary>
        [StringLength(1000)]
        public string? description { get; set; }
    }
}
