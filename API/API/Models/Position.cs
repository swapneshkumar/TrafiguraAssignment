using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Position
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(10)]
        public string SecurityCode { get; set; } = string.Empty;
        
        public int NetQuantity { get; set; }
        
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}