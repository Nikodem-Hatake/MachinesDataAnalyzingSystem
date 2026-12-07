using System.ComponentModel.DataAnnotations;

namespace MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;

public class ErrorReportAddRequest
{
    [Length(10, 2500)]
    [Required]
    public string Description { get; set; }
    public Guid MachineId { get; set; }
}