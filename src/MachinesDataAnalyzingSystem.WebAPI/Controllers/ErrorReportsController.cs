using MachinesDataAnalyzingSystem.Core.Domain.Identity;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MachinesDataAnalyzingSystem.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ErrorReportsController(IErrorReportsService errorReportsService, UserManager<ApplicationUser> userManager) : ControllerBase
{
    [Authorize(Roles = "admin")]
    [HttpGet("accepted/{howMuchToSkip:int}")]
    public async Task<ActionResult<List<ErrorReportThatIsAcceptedResponse>>> GetErrorReportsAcceptedByAdmin(int howMuchToSkip)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if(email is null)
        {
            return Unauthorized("Invalid JWT token.");
        }

        var user = await userManager.FindByEmailAsync(email);
        if(user is null)
        {
            return BadRequest("User not found.");
        }

        return await errorReportsService.GetErrorReportsAcceptedByAdmin(user.Id, howMuchToSkip);
    }

    [Authorize]
    [HttpGet("forUser/{howMuchToSkip:int}")]
    public async Task<ActionResult<List<ErrorReportForUserResponse>>> GetErrorReportsForUser(int howMuchToSkip)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if(email is null)
        {
            return Unauthorized("Invalid JWT token.");
        }

        var user = await userManager.FindByEmailAsync(email);
        if(user is null)
        {
            return BadRequest("User not found.");
        }

        return await errorReportsService.GetErrorReportsForUser(user.Id, howMuchToSkip);
    }

    [Authorize(Roles = "admin")]
    [HttpGet("notAccepted/{howMuchToSkip:int}")]
    public async Task<ActionResult<List<ErrorReportThatIsNotAcceptedResponse>>> GetErrorReportsThatAreNotAccepted(int howMuchToSkip)
    {
        return await errorReportsService.GetErrorReportsThatAreNotAccepted(howMuchToSkip);
    }

    [Authorize(Roles = "admin")]
    [HttpGet("accepted/count")]
    public async Task<ActionResult<ErrorReportsCountResponse>> GetTotalErrorReportsAcceptedByAdminCount()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if(email is null)
        {
            return Unauthorized("Invalid JWT token.");
        }

        var user = await userManager.FindByEmailAsync(email);
        if(user is null)
        {
            return BadRequest("User not found.");
        }

        return await errorReportsService.GetTotalErrorReportsAcceptedByAdminCount(user.Id);
    }

    [Authorize]
    [HttpGet("forUser/count")]
    public async Task<ActionResult<ErrorReportsCountResponse>> GetTotalErrorReportsCountForUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if(email is null)
        {
            return Unauthorized("Invalid JWT token.");
        }

        var user = await userManager.FindByEmailAsync(email);
        if(user is null)
        {
            return BadRequest("User not found.");
        }

        return await errorReportsService.GetTotalErrorReportsCountForUser(user.Id);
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
        var email = User.FindFirstValue(ClaimTypes.Email);
        if(email is null)
        {
            return Unauthorized("Invalid JWT token.");
        }

        var user = await userManager.FindByEmailAsync(email);
        if(user is null)
        {
            return BadRequest("User not found.");
        }

        if(!await errorReportsService.AddErrorReport(errorReportAddRequest, user.Id))
        {
            return BadRequest();
        }
        return Ok();
    }

    [Authorize(Roles = "admin")]
    [HttpPut("accept")]
    public async Task<IActionResult> PutAcceptErrorReport(ErrorReportAcceptRequest errorReportAcceptRequest)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if(email is null)
        {
            return Unauthorized("Invalid JWT token.");
        }

        var user = await userManager.FindByEmailAsync(email);
        if(user is null)
        {
            return BadRequest("User not found.");
        }

        if(!await errorReportsService.AcceptErrorReport(errorReportAcceptRequest, user.Id))
        {
            return BadRequest();
        }
        return Ok();
    }

    [Authorize(Roles = "admin")]
    [HttpPut()]
    public async Task<IActionResult> PutEditErrorReport(ErrorReportEditRequest errorReportEditRequest)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if(email is null)
        {
            return Unauthorized("Invalid JWT token.");
        }

        var user = await userManager.FindByEmailAsync(email);
        if(user is null)
        {
            return BadRequest("User not found.");
        }

        if(!await errorReportsService.EditErrorReport(errorReportEditRequest, user.Id))
        {
            return BadRequest();
        }
        return Ok();
    }
}