using MachinesDataAnalyzingSystem.Shared.HubClients;
using Microsoft.AspNetCore.SignalR;

namespace MachinesDataAnalyzingSystem.Core.Hubs;

public class MachinesHub : Hub<IMachinesHubClient>
{

}