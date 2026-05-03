using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace KayPic.Models
{
    public class Parent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int parent_id { get; set; }
        
        // Lien avec le Persona (utilisateur Identity)
        public string? PersonaId { get; set; }
        [ForeignKey("PersonaId")]
        public Persona? Persona { get; set; }
        
        public string parent_fname { get; set; }
        public string parent_lname { get; set; }
        public string parent_email { get; set; }
        public DateTime created_at { get; set; } = DateTime.Now;
    }
}
