using MachinesDataAnalyzingSystem.Shared.Enums;

namespace MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;

public class ErrorReportThatIsAcceptedResponse
{
    public string Description { get; set; }
    public Guid ErrorReportId { get; set; }
    public ErrorReportStatus ErrorReportStatus { get; set; }
    public string MachineName { get; set; }
    public string MessageSendedBack { get; set; }
    public string UserEmail { get; set; }
}