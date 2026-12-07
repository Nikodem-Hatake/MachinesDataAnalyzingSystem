using MachinesDataAnalyzingSystem.Shared.DTO.Machines;

namespace MachinesDataAnalyzingSystem.Shared.HubClients;

public interface IMachinesHubClient
{
    Task MachineAdded(MachineResponse machineResponse);
    Task MachineDeleted(MachineDeleteRequest machineDeleteRequest);
    Task MachineEdited(MachineResponse machineResponse);
}