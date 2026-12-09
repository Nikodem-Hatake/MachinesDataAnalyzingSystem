using MachinesDataAnalyzingSystem.Shared.HubClients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MachinesDataAnalyzingSystem.Core.Hubs;

[Authorize(Roles = "admin")]
public class ErrorReportsForAdminHub : Hub<IErrorReportsForAdminHubClient>
{

}