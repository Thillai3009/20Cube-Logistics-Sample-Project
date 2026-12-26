using HostelMaintenance.Api.Data;
using HostelMaintenance.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelMaintenance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceRequestsController : ControllerBase
{
    private readonly AppDbContext _context;

    public MaintenanceRequestsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/MaintenanceRequests
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var requests = await _context.MaintenanceRequests
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return Ok(requests);
    }

    // GET: api/MaintenanceRequests/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await _context.MaintenanceRequests.FindAsync(id);

        if (request == null)
            return NotFound();

        return Ok(request);
    }

    // POST: api/MaintenanceRequests
    [HttpPost]
    public async Task<IActionResult> Create(MaintenanceRequest request)
    {
        bool exists = await _context.MaintenanceRequests
            .AnyAsync(r => r.RequestCode == request.RequestCode);

        if (exists)
            return BadRequest("Request code already exists.");

        request.Id = 0;
        request.CreatedAt = DateTime.UtcNow;

        _context.MaintenanceRequests.Add(request);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = request.Id }, request);
    }

    // PUT: api/MaintenanceRequests/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, MaintenanceRequest updatedRequest)
    {
        var request = await _context.MaintenanceRequests.FindAsync(id);

        if (request == null)
            return NotFound();

        bool exists = await _context.MaintenanceRequests
            .AnyAsync(r => r.RequestCode == updatedRequest.RequestCode && r.Id != id);

        if (exists)
            return BadRequest("Request code already exists.");

        request.RequestCode = updatedRequest.RequestCode;
        request.StudentName = updatedRequest.StudentName;
        request.RoomNumber = updatedRequest.RoomNumber;
        request.Issue = updatedRequest.Issue;
        request.Status = updatedRequest.Status;

        await _context.SaveChangesAsync();

        return Ok(request);
    }

    // DELETE: api/MaintenanceRequests/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var request = await _context.MaintenanceRequests.FindAsync(id);

        if (request == null)
            return NotFound();

        _context.MaintenanceRequests.Remove(request);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}