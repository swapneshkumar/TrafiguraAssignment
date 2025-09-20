using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using Moq;
using API.Data;
using API.Models;
using API.Services;
using API.DTOs;
using API.Profiles;

namespace API.Tests
{
    public class TransactionServiceTests : IDisposable
    {
        private readonly EquityDbContext _context;
        private readonly IMapper _mapper;
        private readonly Mock<IServiceProvider> _mockServiceProvider;
        private readonly Mock<IServiceScope> _mockServiceScope;
        private readonly Mock<IPositionService> _mockPositionService;
        private readonly TransactionService _transactionService;

        public TransactionServiceTests()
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

            _mockServiceProvider = new Mock<IServiceProvider>();
            _mockServiceScope = new Mock<IServiceScope>();
            _mockPositionService = new Mock<IPositionService>();

            var mockScopeProvider = new Mock<IServiceProvider>();
            mockScopeProvider.Setup(x => x.GetRequiredService<IPositionService>())
                           .Returns(_mockPositionService.Object);

            _mockServiceScope.Setup(x => x.ServiceProvider).Returns(mockScopeProvider.Object);
            _mockServiceProvider.Setup(x => x.CreateScope()).Returns(_mockServiceScope.Object);

            _transactionService = new TransactionService(_context, _mapper, _mockServiceProvider.Object);
        }

        [Fact]
        public async Task CreateTransactionAsync_WithValidData_ShouldCreateTransaction()
        {
            // Arrange
            var createDto = new CreateTransactionDto
            {
                TradeId = 1,
                Version = 1,
                SecurityCode = "AAPL",
                Quantity = 100,
                Action = "Insert",
                BuySell = "Buy"
            };

            // Act
            var result = await _transactionService.CreateTransactionAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.TradeId);
            Assert.Equal("AAPL", result.SecurityCode);
            Assert.Equal(100, result.Quantity);

            var transactionInDb = await _context.Transactions.FirstOrDefaultAsync();
            Assert.NotNull(transactionInDb);
            Assert.Equal("AAPL", transactionInDb.SecurityCode);

            // Verify position service was called
            _mockPositionService.Verify(x => x.UpdatePositionForTransactionAsync(It.IsAny<Transaction>()), Times.Once);
        }

        [Theory]
        [InlineData(0, "Quantity must be greater than 0")]
        [InlineData(-10, "Quantity must be greater than 0")]
        public async Task CreateTransactionAsync_WithInvalidQuantity_ShouldThrowException(int quantity, string expectedMessage)
        {
            // Arrange
            var createDto = new CreateTransactionDto
            {
                TradeId = 1,
                Version = 1,
                SecurityCode = "AAPL",
                Quantity = quantity,
                Action = "Insert",
                BuySell = "Buy"
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => 
                _transactionService.CreateTransactionAsync(createDto));
            
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Theory]
        [InlineData("InvalidAction", "Action must be Insert, Update, or Cancel")]
        [InlineData("", "Action must be Insert, Update, or Cancel")]
        public async Task CreateTransactionAsync_WithInvalidAction_ShouldThrowException(string action, string expectedMessage)
        {
            // Arrange
            var createDto = new CreateTransactionDto
            {
                TradeId = 1,
                Version = 1,
                SecurityCode = "AAPL",
                Quantity = 100,
                Action = action,
                BuySell = "Buy"
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => 
                _transactionService.CreateTransactionAsync(createDto));
            
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Theory]
        [InlineData("InvalidBuySell", "BuySell must be Buy or Sell")]
        [InlineData("", "BuySell must be Buy or Sell")]
        public async Task CreateTransactionAsync_WithInvalidBuySell_ShouldThrowException(string buySell, string expectedMessage)
        {
            // Arrange
            var createDto = new CreateTransactionDto
            {
                TradeId = 1,
                Version = 1,
                SecurityCode = "AAPL",
                Quantity = 100,
                Action = "Insert",
                BuySell = buySell
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => 
                _transactionService.CreateTransactionAsync(createDto));
            
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Theory]
        [InlineData("", "SecurityCode is required")]
        [InlineData("   ", "SecurityCode is required")]
        [InlineData(null, "SecurityCode is required")]
        public async Task CreateTransactionAsync_WithInvalidSecurityCode_ShouldThrowException(string securityCode, string expectedMessage)
        {
            // Arrange
            var createDto = new CreateTransactionDto
            {
                TradeId = 1,
                Version = 1,
                SecurityCode = securityCode,
                Quantity = 100,
                Action = "Insert",
                BuySell = "Buy"
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => 
                _transactionService.CreateTransactionAsync(createDto));
            
            Assert.Equal(expectedMessage, exception.Message);
        }

        [Fact]
        public async Task GetAllTransactionsAsync_ShouldReturnAllTransactionsOrderedById()
        {
            // Arrange
            var transactions = new[]
            {
                new Transaction { TransactionId = 3, TradeId = 1, Version = 1, SecurityCode = "AAPL", Quantity = 100, Action = "Insert", BuySell = "Buy" },
                new Transaction { TransactionId = 1, TradeId = 2, Version = 1, SecurityCode = "GOOGL", Quantity = 50, Action = "Insert", BuySell = "Sell" },
                new Transaction { TransactionId = 2, TradeId = 3, Version = 1, SecurityCode = "MSFT", Quantity = 75, Action = "Insert", BuySell = "Buy" }
            };

            _context.Transactions.AddRange(transactions);
            await _context.SaveChangesAsync();

            // Act
            var result = await _transactionService.GetAllTransactionsAsync();

            // Assert
            var transactionsList = result.ToList();
            Assert.Equal(3, transactionsList.Count);
            Assert.Equal(1, transactionsList[0].TransactionId);
            Assert.Equal(2, transactionsList[1].TransactionId);
            Assert.Equal(3, transactionsList[2].TransactionId);
        }

        [Fact]
        public async Task GetTransactionsByTradeIdAsync_ShouldReturnTransactionsForTradeOrderedByVersion()
        {
            // Arrange
            var transactions = new[]
            {
                new Transaction { TransactionId = 1, TradeId = 1, Version = 2, SecurityCode = "AAPL", Quantity = 100, Action = "Update", BuySell = "Buy" },
                new Transaction { TransactionId = 2, TradeId = 2, Version = 1, SecurityCode = "GOOGL", Quantity = 50, Action = "Insert", BuySell = "Sell" },
                new Transaction { TransactionId = 3, TradeId = 1, Version = 1, SecurityCode = "AAPL", Quantity = 75, Action = "Insert", BuySell = "Buy" }
            };

            _context.Transactions.AddRange(transactions);
            await _context.SaveChangesAsync();

            // Act
            var result = await _transactionService.GetTransactionsByTradeIdAsync(1);

            // Assert
            var transactionsList = result.ToList();
            Assert.Equal(2, transactionsList.Count);
            Assert.Equal(1, transactionsList[0].Version); // First version
            Assert.Equal(2, transactionsList[1].Version); // Second version
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}