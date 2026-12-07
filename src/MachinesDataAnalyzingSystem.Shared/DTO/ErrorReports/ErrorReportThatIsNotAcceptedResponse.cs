namespace MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;

public class ErrorReportThatIsNotAcceptedResponse
{
    public string Description { get; set; }
    public Guid ErrorReportId { get; set; }
    public Guid MachineId { get; set; }
    public Guid UserId { get; set; }
}