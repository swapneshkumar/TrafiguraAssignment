using Microsoft.EntityFrameworkCore;
using API.Data;
using API.Models;
using API.Services;

namespace API.Utils
{
    public static class DataSeeder
    {
        public static async Task SeedExampleDataAsync(EquityDbContext context, IPositionService positionService)
        {
            // Clear existing data
            context.Positions.RemoveRange(context.Positions);
            context.Transactions.RemoveRange(context.Transactions);
            await context.SaveChangesAsync();

            // Add the example transactions from requirements
            var transactions = new[]
            {
                new Transaction { TradeId = 1, Version = 1, SecurityCode = "REL", Quantity = 50, Action = "Insert", BuySell = "Buy", CreatedAt = DateTime.UtcNow.AddMinutes(-6) },
                new Transaction { TradeId = 2, Version = 1, SecurityCode = "ITC", Quantity = 40, Action = "Insert", BuySell = "Sell", CreatedAt = DateTime.UtcNow.AddMinutes(-5) },
                new Transaction { TradeId = 3, Version = 1, SecurityCode = "INF", Quantity = 70, Action = "Insert", BuySell = "Buy", CreatedAt = DateTime.UtcNow.AddMinutes(-4) },
                new Transaction { TradeId = 1, Version = 2, SecurityCode = "REL", Quantity = 60, Action = "Update", BuySell = "Buy", CreatedAt = DateTime.UtcNow.AddMinutes(-3) },
                new Transaction { TradeId = 2, Version = 2, SecurityCode = "ITC", Quantity = 30, Action = "Cancel", BuySell = "Buy", CreatedAt = DateTime.UtcNow.AddMinutes(-2) },
                new Transaction { TradeId = 4, Version = 1, SecurityCode = "INF", Quantity = 20, Action = "Insert", BuySell = "Sell", CreatedAt = DateTime.UtcNow.AddMinutes(-1) }
            };

            context.Transactions.AddRange(transactions);
            await context.SaveChangesAsync();

            // Recalculate positions
            await positionService.RecalculateAllPositionsAsync();
        }
    }
}