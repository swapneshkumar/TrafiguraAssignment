namespace API.DTOs
{
    public class TransactionDto
    {
        public int TransactionId { get; set; }
        public int TradeId { get; set; }
        public int Version { get; set; }
        public string SecurityCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Action { get; set; } = string.Empty;
        public string BuySell { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    
    public class CreateTransactionDto
    {
        public int TradeId { get; set; }
        public int Version { get; set; }
        public string SecurityCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Action { get; set; } = string.Empty;
        public string BuySell { get; set; } = string.Empty;
    }
    
    public class PositionDto
    {
        public int Id { get; set; }
        public string SecurityCode { get; set; } = string.Empty;
        public int NetQuantity { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}