using MachinesDataAnalyzingSystem.Shared.DTO.Machines;

namespace MachinesDataAnalyzingSystem.Core.ServiceContracts;

public interface IMachinesService
{
    Task<MachineResponse?> AddMachine(MachineAddRequest machineAddRequest);
    Task<bool> DeleteMachine(MachineDeleteRequest machineDeleteRequest);
    Task<MachineResponse?> EditMachine(MachineEditRequest machineEditRequest);
    Task<List<MachineResponse>> GetMachines();
}