using Microsoft.AspNetCore.Mvc;
using SmartSupportAPI.Data;
using SmartSupportAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace SmartSupportAPI.Data
{
    [ApiController]
    [Route("SmartSupportAPI/[controller]")]
    public class TicketController:Controller
    {
        private readonly AppDbContext _context;
        public TicketController(AppDbContext context)
        {
            _context=context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] Ticket ticket)
        {
            ticket.CreatedAt=DateTime.Now;
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Ticket created successfully", ticketId = ticket.Id });
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetAllTickets()
        {
            var tickets=await _context.Tickets.OrderByDescending(t=>t.CreatedAt).ToListAsync();
            return Ok(tickets);
        }

        [HttpGet("analytics")]
        public async Task<ActionResult<IEnumerable<DailyAnalyticsSummary>>> GetDailyAnalytics()
        {
            try
            {
                // Fetch the aggregated insights sorted from most recent date down
                var summaries = await _context.DailyAnalyticsSummaries
                    .OrderByDescending(s => s.LogDate)
                    .ToListAsync();

                if (!summaries.Any())
                {
                    return NotFound(new { message = "No analytics reports generated yet by Databricks pipelines." });
                }

                return Ok(summaries);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error pulling analytics records", details = ex.Message });
            }
        }
    }
}