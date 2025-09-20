using API.Models;
using API.DTOs;

namespace API.Services
{
    public interface ITransactionService
    {
        Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto transactionDto);
        Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync();
        Task<TransactionDto?> GetTransactionByIdAsync(int id);
        Task<IEnumerable<TransactionDto>> GetTransactionsByTradeIdAsync(int tradeId);
    }
    
    public interface IPositionService
    {
        Task<IEnumerable<PositionDto>> GetAllPositionsAsync();
        Task<PositionDto?> GetPositionBySecurityCodeAsync(string securityCode);
        Task RecalculateAllPositionsAsync();
        Task UpdatePositionForTransactionAsync(Transaction transaction);
    }
}