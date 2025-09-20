using Microsoft.AspNetCore.Mvc;
using API.Services;
using API.DTOs;
using API.Data;
using API.Utils;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PositionsController : ControllerBase
    {
        private readonly IPositionService _positionService;
        private readonly EquityDbContext _context;

        public PositionsController(IPositionService positionService, EquityDbContext context)
        {
            _positionService = positionService;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PositionDto>>> GetAllPositions()
        {
            try
            {
                var positions = await _positionService.GetAllPositionsAsync();
                return Ok(positions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{securityCode}")]
        public async Task<ActionResult<PositionDto>> GetPositionBySecurityCode(string securityCode)
        {
            try
            {
                var position = await _positionService.GetPositionBySecurityCodeAsync(securityCode);
                
                if (position == null)
                {
                    return NotFound($"Position for security {securityCode} not found.");
                }
                
                return Ok(position);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("recalculate")]
        public async Task<ActionResult> RecalculateAllPositions()
        {
            try
            {
                await _positionService.RecalculateAllPositionsAsync();
                return Ok(new { message = "Positions recalculated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("seed-example-data")]
        public async Task<ActionResult> SeedExampleData()
        {
            try
            {
                await DataSeeder.SeedExampleDataAsync(_context, _positionService);
                return Ok(new { 
                    message = "Example data seeded successfully.",
                    expectedResults = "REL: +60, ITC: 0, INF: +50"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}