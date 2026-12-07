using MachinesDataAnalyzingSystem.Core.Hubs;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.Machines;
using MachinesDataAnalyzingSystem.Shared.HubClients;
using MachinesDataAnalyzingSystem.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace MachinesDataAnalyzingSystem.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MachinesController(IMachinesService machinesService, IHubContext<MachinesHub, IMachinesHubClient> machinesHub) : ControllerBase
{
    [Authorize(Roles = "admin")]
    [HttpDelete]
    public async Task<IActionResult> DeleteMachine(MachineDeleteRequest machineDeleteRequest)
    {
        if(await machinesService.DeleteMachine(machineDeleteRequest))
        {
            await machinesHub.Clients.All.MachineDeleted(machineDeleteRequest);
            return Ok();
        }
        return BadRequest("Invalid request.");
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<MachineResponse>>> GetMachines()
    {
        return await machinesService.GetMachines();
    }

    [HttpGet("forService")]
    [ServiceFilter<APIKeyAuthorizationFilter>]
    public async Task<ActionResult<List<MachineResponse>>> GetMachinesForService()
    {
        return await GetMachines();
    }

    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<IActionResult> PostMachine(MachineAddRequest machineAddRequest)
    {
        var machine = await machinesService.AddMachine(machineAddRequest);
        if(machine is not null)
        {
            await machinesHub.Clients.All.MachineAdded(machine);
            return Created();
        }
        return BadRequest("Invalid request.");
    }

    [Authorize(Roles = "admin")]
    [HttpPut]
    public async Task<IActionResult> PutMachine(MachineEditRequest machineEditRequest)
    {
        var machine = await machinesService.EditMachine(machineEditRequest);
        if(machine is not null)
        {
            await machinesHub.Clients.All.MachineEdited(machine);
            return Ok();
        }
        return BadRequest("Invalid request");
    }
}