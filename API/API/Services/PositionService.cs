using Microsoft.EntityFrameworkCore;
using AutoMapper;
using API.Data;
using API.Models;
using API.DTOs;

namespace API.Services
{
    public class PositionService : IPositionService
    {
        private readonly EquityDbContext _context;
        private readonly IMapper _mapper;

        public PositionService(EquityDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PositionDto>> GetAllPositionsAsync()
        {
            var positions = await _context.Positions
                .OrderBy(p => p.SecurityCode)
                .ToListAsync();

            return _mapper.Map<IEnumerable<PositionDto>>(positions);
        }

        public async Task<PositionDto?> GetPositionBySecurityCodeAsync(string securityCode)
        {
            var position = await _context.Positions
                .FirstOrDefaultAsync(p => p.SecurityCode == securityCode);

            return position != null ? _mapper.Map<PositionDto>(position) : null;
        }

        public async Task RecalculateAllPositionsAsync()
        {
            // Clear existing positions
            _context.Positions.RemoveRange(_context.Positions);

            // Get all active trades (latest version for each TradeId)
            var activeTrades = await GetActiveTradesAsync();

            // Group by SecurityCode and calculate net positions
            var positionGroups = activeTrades.GroupBy(t => t.SecurityCode);

            foreach (var group in positionGroups)
            {
                var netQuantity = CalculateNetQuantity(group);

                //if (netQuantity != 0) // Only create position if non-zero
                //{
                var position = new Position
                {
                    SecurityCode = group.Key,
                    NetQuantity = netQuantity,
                    LastUpdated = DateTime.UtcNow
                };

                _context.Positions.Add(position);
                // }
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdatePositionForTransactionAsync(Transaction transaction)
        {
            // For efficiency, we'll recalculate all positions
            // In a production system, you might optimize this to only update affected securities
            await RecalculateAllPositionsAsync();
        }

        private async Task<List<Transaction>> GetActiveTradesAsync()
        {
            // Get the latest version for each TradeId
            var latestVersions = await _context.Transactions
                .GroupBy(t => t.TradeId)
                .Select(g => new { TradeId = g.Key, MaxVersion = g.Max(t => t.Version) })
                .ToListAsync();

            var activeTrades = new List<Transaction>();

            foreach (var latest in latestVersions)
            {
                var transaction = await _context.Transactions
                    .FirstOrDefaultAsync(t => t.TradeId == latest.TradeId && t.Version == latest.MaxVersion);

                if (transaction != null)
                {
                    activeTrades.Add(transaction);
                }
            }

            return activeTrades;
        }

        private int CalculateNetQuantity(IGrouping<string, Transaction> securityGroup)
        {
            int netQuantity = 0;

            foreach (var transaction in securityGroup)
            {
                int quantity = transaction.Quantity;

                // If transaction is cancelled, treat quantity as 0
                if (transaction.Action.Equals("Cancel", StringComparison.OrdinalIgnoreCase))
                {
                    quantity = 0;
                }
                else
                {
                    // Apply Buy/Sell logic for non-cancelled transactions
                    if (transaction.BuySell.Equals("Sell", StringComparison.OrdinalIgnoreCase))
                    {
                        quantity = -quantity;
                    }
                }

                netQuantity += quantity;
            }

            return netQuantity;
        }
    }
}