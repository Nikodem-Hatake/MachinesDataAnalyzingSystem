using MachinesDataAnalyzingSystem.Shared.Enums;

namespace MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;

public class ErrorReportForUserResponse
{
    public string Description { get; set; }
    public Guid ErrorReportId { get; set; }
    public ErrorReportStatus ErrorReportStatus { get; set; }
    public string MachineName { get; set; }
    public string MessageSendedBack { get; set; }
}