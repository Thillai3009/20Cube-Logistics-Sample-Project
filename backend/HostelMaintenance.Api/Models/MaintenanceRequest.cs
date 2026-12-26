using System;
using System.ComponentModel.DataAnnotations;

namespace HostelMaintenance.Api.Models;

public class MaintenanceRequest
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string RequestCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string StudentName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Issue { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}