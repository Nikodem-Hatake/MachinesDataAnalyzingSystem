using MachinesDataAnalyzingSystem.Shared.HubClients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MachinesDataAnalyzingSystem.Core.Hubs;

[Authorize]
public class ErrorReportsForUserHub : Hub<IErrorReportsForUserHubClient>
{

}