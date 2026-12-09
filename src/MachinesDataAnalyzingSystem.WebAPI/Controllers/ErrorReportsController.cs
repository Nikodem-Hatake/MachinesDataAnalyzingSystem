using MachinesDataAnalyzingSystem.Core.Hubs;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.HubClients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace MachinesDataAnalyzingSystem.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ErrorReportsController(IHubContext<ErrorReportsForUserHub, IErrorReportsForUserHubClient> errorReportsForUserHub,
    IHubContext<ErrorReportsForAdminHub, IErrorReportsForAdminHubClient> errorReportsForAdminHub, 
    IErrorReportsService errorReportsService) : ControllerBase
{
    [Authorize(Roles = "admin")]
    [HttpGet("accepted/{howMuchToSkip:int}/{sortBy?}/{ascending:bool:required}")]
    public async Task<ActionResult<List<ErrorReportThatIsAcceptedResponse>>> GetErrorReportsAcceptedByAdmin
        (int howMuchToSkip, string? sortBy, bool ascending)
    {
        if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid JWT token.");
        }

        return await errorReportsService.GetErrorReportsAcceptedByAdmin(userId, howMuchToSkip, sortBy, ascending);
    }

    [Authorize]
    [HttpGet("forUser/{howMuchToSkip:int:required}/{sortBy?}/{ascending:bool:required}")]
    public async Task<ActionResult<List<ErrorReportForUserResponse>>> GetErrorReportsForUser(int howMuchToSkip, string? sortBy, bool ascending)
    {
        if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid JWT token.");
        }

        return await errorReportsService.GetErrorReportsForUser(userId, howMuchToSkip, sortBy, ascending);
    }

    [Authorize(Roles = "admin")]
    [HttpGet("notAccepted/{howMuchToSkip:int}/{sortBy?}/{ascending:bool:required}")]
    public async Task<ActionResult<List<ErrorReportThatIsNotAcceptedResponse>>> GetErrorReportsThatAreNotAccepted
        (int howMuchToSkip, string? sortBy, bool ascending)
    {
        return await errorReportsService.GetErrorReportsThatAreNotAccepted(howMuchToSkip, sortBy, ascending);
    }

    [Authorize(Roles = "admin")]
    [HttpGet("accepted/count")]
    public async Task<ActionResult<ErrorReportsCountResponse>> GetTotalErrorReportsAcceptedByAdminCount()
    {
        if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid JWT token.");
        }

        return await errorReportsService.GetTotalErrorReportsAcceptedByAdminCount(userId);
    }

    [Authorize]
    [HttpGet("forUser/count")]
    public async Task<ActionResult<ErrorReportsCountResponse>> GetTotalErrorReportsCountForUser()
    {
        if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid JWT token.");
        }

        return await errorReportsService.GetTotalErrorReportsCountForUser(userId);
    }

    [Authorize(Roles = "admin")]
    [HttpGet("notAccepted/count")]
    public async Task<ActionResult<ErrorReportsCountResponse>> GetTotalErrorReportsCountThatAreNotAccepted()
    {
        return await errorReportsService.GetTotalErrorReportsCountThatAreNotAccepted();
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> PostErrorReport(ErrorReportAddRequest errorReportAddRequest)
    {
        if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid JWT token.");
        }

        if(!await errorReportsService.AddErrorReport(errorReportAddRequest, userId))
        {
            return BadRequest();
        }
        await errorReportsForAdminHub.Clients.All.ErrorReportAdded();
        return Ok();
    }

    [Authorize(Roles = "admin")]
    [HttpPut("accept")]
    public async Task<IActionResult> PutAcceptErrorReport(ErrorReportAcceptRequest errorReportAcceptRequest)
    {
        if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var adminId))
        {
            return Unauthorized("Invalid JWT token.");
        }

        var userId = await errorReportsService.AcceptErrorReport(errorReportAcceptRequest, adminId);
        if(userId is null)
        {
            return BadRequest();
        }
        await errorReportsForAdminHub.Clients.All.ErrorReportAccepted();
        await errorReportsForUserHub.Clients.User(userId.ToString()).ErrorReportUpdated();
        return Ok();
    }

    [Authorize(Roles = "admin")]
    [HttpPut()]
    public async Task<IActionResult> PutEditErrorReport(ErrorReportEditRequest errorReportEditRequest)
    {
        if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var adminId))
        {
            return Unauthorized("Invalid JWT token.");
        }

        var userId = await errorReportsService.EditErrorReport(errorReportEditRequest, adminId);
        if(userId is null)
        {
            return BadRequest();
        }
        await errorReportsForUserHub.Clients.User(userId.ToString()).ErrorReportUpdated();
        return Ok();
    }
}