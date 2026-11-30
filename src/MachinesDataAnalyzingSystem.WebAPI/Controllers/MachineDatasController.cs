using MachinesDataAnalyzingSystem.Core.Hubs;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.MachineDatas;
using MachinesDataAnalyzingSystem.Shared.Enums;
using MachinesDataAnalyzingSystem.Shared.HubClients;
using MachinesDataAnalyzingSystem.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace MachinesDataAnalyzingSystem.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MachineDatasController(IMachineDatasService machineDataService, IHubContext<AdminHub, IAdminHubClient> adminHub) : ControllerBase
{
    [Authorize(Roles = "admin")]
    [HttpGet]
    public async Task<ActionResult<MachineDatasCountResponse>> GetMachineDatasCount()
    {
        return await machineDataService.GetMachineDatasCount();
    }

    [HttpPost]
    [ServiceFilter<APIKeyAuthorizationFilter>]
    public async Task<IActionResult> PostMachineData(MachineDataDTO machineDataDTO)
    {
        if(await machineDataService.AddMachineData(machineDataDTO))
        {
            await adminHub.Clients.All.MachineDatasCountUpdated(CountUpdateStatus.increased);
            return Created();
        }
        return BadRequest($"Machine with Id {machineDataDTO.MachineId} was not found.");
    }
}