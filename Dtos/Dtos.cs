using System.ComponentModel.DataAnnotations;
using ComplaintApi.Models;

namespace ComplaintApi.Dtos;

public record LoginRequest([Required] string Username, [Required] string Password);
public record LoginResponse(string Token, string Username, string FullName, string Role);

public class CreateComplaintDto
{
    [Required, StringLength(150, MinimumLength = 5)] public string Title { get; set; } = null!;
    [Required] public ComplaintCategory Category { get; set; }
    [Required] public ComplaintPriority Priority { get; set; }
    [Required, StringLength(2000, MinimumLength = 10)] public string Description { get; set; } = null!;
}

public class UpdateStatusDto
{
    [Required] public ComplaintStatus Status { get; set; }
    [StringLength(1000)] public string? AdminRemark { get; set; }
}

public record ComplaintDto(
    int Id, string TicketNumber, string Title, string Category, string Priority,
    string Description, string Status, string? AdminRemark,
    string RaisedBy, DateTime CreatedAt, DateTime? UpdatedAt);
