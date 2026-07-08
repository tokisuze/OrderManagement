using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Api.Data;
using OrderManagement.Api.Models;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("birthday-completed-orders")]
    public async Task<ActionResult<IEnumerable<BirthdayCompletedOrderReport>>> GetBirthdayCompletedOrders()
    {
        var result = await _context.BirthdayCompletedOrderReports
            .FromSqlRaw("SELECT * FROM get_birthday_completed_orders()")
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("hourly-average-check")]
    public async Task<ActionResult<IEnumerable<HourlyAverageCheckReport>>> GetHourlyAverageCheck()
    {
        var result = await _context.HourlyAverageCheckReports
            .FromSqlRaw("SELECT * FROM get_hourly_average_check()")
            .ToListAsync();

        return Ok(result);
    }
}