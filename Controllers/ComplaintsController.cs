using System.Security.Claims;
using ComplaintApi.Data;
using ComplaintApi.Dtos;
using ComplaintApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintApi.Controllers;

[ApiController]
[Authorize]
[Route("api/complaints")]
public class ComplaintsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ComplaintsController(AppDbContext db) => _db = db;

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static ComplaintDto ToDto(Complaint c) => new(
        c.Id, c.TicketNumber, c.Title, c.Category.ToString(), c.Priority.ToString(),
        c.Description, c.Status.ToString(), c.AdminRemark,
        c.User?.FullName ?? "", c.CreatedDate, c.UpdatedDate);

    /// Users get only their own complaints; admins get all. Supports filter + search.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ComplaintDto>>> GetAll(
        [FromQuery] ComplaintStatus? status, [FromQuery] ComplaintPriority? priority, [FromQuery] string? search)
    {
        var q = _db.Complaints.Include(c => c.User).AsNoTracking().AsQueryable();

        if (!User.IsInRole(Roles.Admin)) q = q.Where(c => c.UserId == CurrentUserId);
        if (status.HasValue) q = q.Where(c => c.Status == status);
        if (priority.HasValue) q = q.Where(c => c.Priority == priority);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(c => c.TicketNumber.Contains(s) || c.Title.Contains(s));
        }

        var list = await q.OrderByDescending(c => c.CreatedDate).ToListAsync();
        return Ok(list.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ComplaintDto>> GetById(int id)
    {
        var c = await _db.Complaints.Include(x => x.User).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (c is null || (!User.IsInRole(Roles.Admin) && c.UserId != CurrentUserId))
            return NotFound(new ProblemDetails { Status = 404, Title = "Complaint not found." });
        return Ok(ToDto(c));
    }

    [HttpPost]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult<ComplaintDto>> Create(CreateComplaintDto dto)
    {
        var c = new Complaint
        {
            Title = dto.Title.Trim(),
            Category = dto.Category,
            Priority = dto.Priority,
            Description = dto.Description.Trim(),
            Status = ComplaintStatus.Open,
            UserId = CurrentUserId
        };
        _db.Complaints.Add(c);
        await _db.SaveChangesAsync();           // TicketNumber is populated from the DB sequence
        await _db.Entry(c).Reference(x => x.User).LoadAsync();
        return CreatedAtAction(nameof(GetById), new { id = c.Id }, ToDto(c));
    }

    /// Admin only: Open -> InProgress -> Resolved (forward only), plus remark.
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ComplaintDto>> UpdateStatus(int id, UpdateStatusDto dto)
    {
        var c = await _db.Complaints.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return NotFound(new ProblemDetails { Status = 404, Title = "Complaint not found." });

        if (dto.Status < c.Status)
            return BadRequest(new ProblemDetails { Status = 400, Title = $"Cannot move status back from {c.Status} to {dto.Status}." });
        if (dto.Status > c.Status + 1)
            return BadRequest(new ProblemDetails { Status = 400, Title = "Status must progress one step at a time: Open → InProgress → Resolved." });

        c.Status = dto.Status;
        c.AdminRemark = string.IsNullOrWhiteSpace(dto.AdminRemark) ? c.AdminRemark : dto.AdminRemark.Trim();
        c.UpdatedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(ToDto(c));
    }
}
