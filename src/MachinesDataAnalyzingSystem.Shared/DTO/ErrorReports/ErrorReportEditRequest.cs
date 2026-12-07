using MachinesDataAnalyzingSystem.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;

public class ErrorReportEditRequest
{
    public Guid ErrorReportId { get; set; }
    public ErrorReportStatus ErrorReportStatus { get; set; }
    [Length(0, 2500)]
    [Required]
    public string MessageSendedBack { get; set; }
}