using MachinesDataAnalyzingSystem.Shared.Enums;

namespace MachinesDataAnalyzingSystem.Shared.HubClients;
public interface IAdminHubClient
{
    Task AccountsCountUpdated(CountUpdateStatus adminCountUpdateStatus, CountUpdateStatus nonAdminCountUpdateStatus);
    Task MachineDatasCountUpdated(CountUpdateStatus countUpdateStatus);
}