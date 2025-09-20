using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }
        
        [Required]
        public int TradeId { get; set; }
        
        [Required]
        public int Version { get; set; }
        
        [Required]
        [MaxLength(10)]
        public string SecurityCode { get; set; } = string.Empty;
        
        [Required]
        public int Quantity { get; set; }
        
        [Required]
        [MaxLength(10)]
        public string Action { get; set; } = string.Empty; // Insert, Update, Cancel
        
        [Required]
        [MaxLength(4)]
        public string BuySell { get; set; } = string.Empty; // Buy, Sell
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}