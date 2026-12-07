using MachinesDataAnalyzingSystem.Core.Domain.Entities;
using MachinesDataAnalyzingSystem.Core.Domain.RepositoryContracts;
using MachinesDataAnalyzingSystem.Core.Helpers;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.Machines;

namespace MachinesDataAnalyzingSystem.Core.Services;

public class MachinesService(IMachinesRepository machinesRepository) : IMachinesService
{
    public async Task<MachineResponse?> AddMachine(MachineAddRequest machineAddRequest)
    {
        var machine = new Machine()
        {
            Id = Guid.NewGuid(),
            Name = machineAddRequest.MachineName
        };
        try
        {
            ValidationHelper.ModelValidation(machine);
        }
        catch(Exception)
        {
            return null;
        }

        if(!await machinesRepository.AddMachine(machine))
        {
            return null;
        }

        return machine.ToDTO();
    }

    public async Task<bool> DeleteMachine(MachineDeleteRequest machineDeleteRequest)
    {
        return await machinesRepository.DeleteMachine(machineDeleteRequest.MachineId);
    }

    public async Task<MachineResponse?> EditMachine(MachineEditRequest machineEditRequest)
    {
        var machine = new Machine()
        {
            Id = machineEditRequest.MachineId,
            Name = machineEditRequest.NewMachineName
        };

        try
        {
            ValidationHelper.ModelValidation(machine);
        }
        catch(Exception)
        {
            return null;
        }

        if(!await machinesRepository.EditMachine(machine))
        {
            return null;
        }
        return machine.ToDTO();
    }

    public async Task<List<MachineResponse>> GetMachines()
    {
        var machines = await machinesRepository.GetMachines();
        return machines.Select(x => x.ToDTO()).ToList();
    }
}
