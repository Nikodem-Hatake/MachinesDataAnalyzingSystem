using MachinesDataAnalyzingSystem.Shared.DTO.Machine;

namespace MachinesDataAnalyzingSystem.Shared.HubClients;

public interface IMachinesHubClient
{
    Task MachineAdded(MachineResponse machineResponse);
    Task MachineDeleted(MachineDeleteRequest machineDeleteRequest);
    Task MachineEdited(MachineResponse machineResponse);
}