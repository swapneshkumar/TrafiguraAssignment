using Xunit;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using API.Data;
using API.Models;
using API.Services;
using API.Profiles;

namespace API.Tests
{
    public class PositionServiceTests : IDisposable
    {
        private readonly EquityDbContext _context;
        private readonly IMapper _mapper;
        private readonly PositionService _positionService;

        public PositionServiceTests()
        {
            var options = new DbContextOptionsBuilder<EquityDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new EquityDbContext(options);
            
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AutoMapperProfile>();
            });
            _mapper = configuration.CreateMapper();
            
            _positionService = new PositionService(_context, _mapper);
        }

        [Fact]
        public async Task RecalculateAllPositionsAsync_WithExampleTransactions_ShouldProduceCorrectPositions()
        {
            // Arrange - Add the example transactions from requirements
            var transactions = new[]
            {
                new Transaction { TransactionId = 1, TradeId = 1, Version = 1, SecurityCode = "REL", Quantity = 50, Action = "Insert", BuySell = "Buy" },
                new Transaction { TransactionId = 2, TradeId = 2, Version = 1, SecurityCode = "ITC", Quantity = 40, Action = "Insert", BuySell = "Sell" },
                new Transaction { TransactionId = 3, TradeId = 3, Version = 1, SecurityCode = "INF", Quantity = 70, Action = "Insert", BuySell = "Buy" },
                new Transaction { TransactionId = 4, TradeId = 1, Version = 2, SecurityCode = "REL", Quantity = 60, Action = "Update", BuySell = "Buy" },
                new Transaction { TransactionId = 5, TradeId = 2, Version = 2, SecurityCode = "ITC", Quantity = 30, Action = "Cancel", BuySell = "Buy" },
                new Transaction { TransactionId = 6, TradeId = 4, Version = 1, SecurityCode = "INF", Quantity = 20, Action = "Insert", BuySell = "Sell" }
            };

            _context.Transactions.AddRange(transactions);
            await _context.SaveChangesAsync();

            // Act
            await _positionService.RecalculateAllPositionsAsync();

            // Assert
            var positions = await _context.Positions.ToListAsync();
            
            // Expected results: REL: +60, ITC: 0, INF: +50
            var relPosition = positions.FirstOrDefault(p => p.SecurityCode == "REL");
            var itcPosition = positions.FirstOrDefault(p => p.SecurityCode == "ITC");
            var infPosition = positions.FirstOrDefault(p => p.SecurityCode == "INF");

            Assert.NotNull(relPosition);
            Assert.Equal(60, relPosition.NetQuantity); // Trade 1 v2: 60 Buy

            Assert.Null(itcPosition); // Trade 2 v2: Cancelled, no position

            Assert.NotNull(infPosition);
            Assert.Equal(50, infPosition.NetQuantity); // Trade 3 v1: 70 Buy + Trade 4 v1: -20 Sell = 50
        }

        [Fact]
        public async Task RecalculateAllPositionsAsync_WithBuyAndSellTransactions_ShouldCalculateNetCorrectly()
        {
            // Arrange
            var transactions = new[]
            {
                new Transaction { TransactionId = 1, TradeId = 1, Version = 1, SecurityCode = "AAPL", Quantity = 100, Action = "Insert", BuySell = "Buy" },
                new Transaction { TransactionId = 2, TradeId = 2, Version = 1, SecurityCode = "AAPL", Quantity = 30, Action = "Insert", BuySell = "Sell" },
                new Transaction { TransactionId = 3, TradeId = 3, Version = 1, SecurityCode = "AAPL", Quantity = 20, Action = "Insert", BuySell = "Buy" }
            };

            _context.Transactions.AddRange(transactions);
            await _context.SaveChangesAsync();

            // Act
            await _positionService.RecalculateAllPositionsAsync();

            // Assert
            var positions = await _context.Positions.ToListAsync();
            var aaplPosition = positions.FirstOrDefault(p => p.SecurityCode == "AAPL");

            Assert.NotNull(aaplPosition);
            Assert.Equal(90, aaplPosition.NetQuantity); // 100 - 30 + 20 = 90
        }

        [Fact]
        public async Task RecalculateAllPositionsAsync_WithUpdateAction_ShouldUseLatestVersion()
        {
            // Arrange
            var transactions = new[]
            {
                new Transaction { TransactionId = 1, TradeId = 1, Version = 1, SecurityCode = "GOOGL", Quantity = 50, Action = "Insert", BuySell = "Buy" },
                new Transaction { TransactionId = 2, TradeId = 1, Version = 2, SecurityCode = "GOOGL", Quantity = 75, Action = "Update", BuySell = "Buy" }
            };

            _context.Transactions.AddRange(transactions);
            await _context.SaveChangesAsync();

            // Act
            await _positionService.RecalculateAllPositionsAsync();

            // Assert
            var positions = await _context.Positions.ToListAsync();
            var googlPosition = positions.FirstOrDefault(p => p.SecurityCode == "GOOGL");

            Assert.NotNull(googlPosition);
            Assert.Equal(75, googlPosition.NetQuantity); // Should use version 2: 75
        }

        [Fact]
        public async Task RecalculateAllPositionsAsync_WithCancelAction_ShouldIgnoreTradeCompletely()
        {
            // Arrange
            var transactions = new[]
            {
                new Transaction { TransactionId = 1, TradeId = 1, Version = 1, SecurityCode = "MSFT", Quantity = 50, Action = "Insert", BuySell = "Buy" },
                new Transaction { TransactionId = 2, TradeId = 1, Version = 2, SecurityCode = "MSFT", Quantity = 100, Action = "Cancel", BuySell = "Sell" }
            };

            _context.Transactions.AddRange(transactions);
            await _context.SaveChangesAsync();

            // Act
            await _positionService.RecalculateAllPositionsAsync();

            // Assert
            var positions = await _context.Positions.ToListAsync();
            var msftPosition = positions.FirstOrDefault(p => p.SecurityCode == "MSFT");

            Assert.Null(msftPosition); // Should be null because trade was cancelled
        }

        [Fact]
        public async Task RecalculateAllPositionsAsync_WithZeroNetPosition_ShouldNotCreatePosition()
        {
            // Arrange
            var transactions = new[]
            {
                new Transaction { TransactionId = 1, TradeId = 1, Version = 1, SecurityCode = "TSLA", Quantity = 50, Action = "Insert", BuySell = "Buy" },
                new Transaction { TransactionId = 2, TradeId = 2, Version = 1, SecurityCode = "TSLA", Quantity = 50, Action = "Insert", BuySell = "Sell" }
            };

            _context.Transactions.AddRange(transactions);
            await _context.SaveChangesAsync();

            // Act
            await _positionService.RecalculateAllPositionsAsync();

            // Assert
            var positions = await _context.Positions.ToListAsync();
            var tslaPosition = positions.FirstOrDefault(p => p.SecurityCode == "TSLA");

            Assert.Null(tslaPosition); // Should be null because net position is zero
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}