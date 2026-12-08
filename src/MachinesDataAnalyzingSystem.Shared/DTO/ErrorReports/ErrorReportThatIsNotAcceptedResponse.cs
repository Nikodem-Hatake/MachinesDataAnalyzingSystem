namespace MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;

public class ErrorReportThatIsNotAcceptedResponse
{
    public string Description { get; set; }
    public Guid ErrorReportId { get; set; }
    public string MachineName { get; set; }
    public string UserEmail { get; set; }
}