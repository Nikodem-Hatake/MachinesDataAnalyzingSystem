namespace MachinesDataAnalyzingSystem.Shared.HubClients;

public interface IErrorReportsForAdminHubClient
{
    Task ErrorReportAccepted();
    Task ErrorReportAdded();
}