using Microsoft.EntityFrameworkCore;
using AutoMapper;
using API.Data;
using API.Models;
using API.DTOs;

namespace API.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly EquityDbContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _serviceProvider;

        public TransactionService(EquityDbContext context, IMapper mapper, IServiceProvider serviceProvider)
        {
            _context = context;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
        }

        public async Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto transactionDto)
        {
            // Validate the transaction
            ValidateTransaction(transactionDto);
            var transaction = _mapper.Map<Transaction>(transactionDto);
            try
            {



                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw;
            }

            // Update positions after transaction is saved using service locator pattern
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var positionService = scope.ServiceProvider.GetRequiredService<IPositionService>();
                    await positionService.UpdatePositionForTransactionAsync(transaction);
                }
            }
            catch (Exception ex)
            {

                throw;
            }

            return _mapper.Map<TransactionDto>(transaction);
        }

        public async Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync()
        {
            var transactions = await _context.Transactions
                .OrderBy(t => t.TransactionId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<TransactionDto>>(transactions);
        }

        public async Task<TransactionDto?> GetTransactionByIdAsync(int id)
        {
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.TransactionId == id);

            return transaction != null ? _mapper.Map<TransactionDto>(transaction) : null;
        }

        public async Task<IEnumerable<TransactionDto>> GetTransactionsByTradeIdAsync(int tradeId)
        {
            var transactions = await _context.Transactions
                .Where(t => t.TradeId == tradeId)
                .OrderBy(t => t.Version)
                .ToListAsync();

            return _mapper.Map<IEnumerable<TransactionDto>>(transactions);
        }

        private void ValidateTransaction(CreateTransactionDto transaction)
        {
            if (transaction.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0");

            if (!IsValidAction(transaction.Action))
                throw new ArgumentException("Action must be Insert, Update, or Cancel");

            if (!IsValidBuySell(transaction.BuySell))
                throw new ArgumentException("BuySell must be Buy or Sell");

            if (string.IsNullOrWhiteSpace(transaction.SecurityCode))
                throw new ArgumentException("SecurityCode is required");
        }

        private bool IsValidAction(string action)
        {
            return action.Equals("Insert", StringComparison.OrdinalIgnoreCase) ||
                   action.Equals("Update", StringComparison.OrdinalIgnoreCase) ||
                   action.Equals("Cancel", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsValidBuySell(string buySell)
        {
            return buySell.Equals("Buy", StringComparison.OrdinalIgnoreCase) ||
                   buySell.Equals("Sell", StringComparison.OrdinalIgnoreCase);
        }
    }
}