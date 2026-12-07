using MachinesDataAnalyzingSystem.DataCollector.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared;
using MachinesDataAnalyzingSystem.Shared.DTO.Machines;
using MachinesDataAnalyzingSystem.Shared.DTO.MachineDatas;
using MachinesDataAnalyzingSystem.Shared.HubClients;
using Microsoft.AspNetCore.SignalR.Client;

namespace MachinesDataAnalyzingSystem.DataCollector.Services;

public class FakeMachineDataCollector : IMachineDataCollector
{
    private List<MachineResponse> _machines = [];
    private readonly Random _random = new();
    private readonly HubConnection _machinesHubConnection;

    public FakeMachineDataCollector(IConfiguration configuration)
    {
        Task.Delay(10000).Wait();    //Waiting for api to be available.
        using var httpClient = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Get, configuration.GetConnectionString("WebAPIGetMachineDataEndpoint"));
        request.Headers.Add(GlobalConstants.API_KEY_HEADER_NAME, configuration["APIKey"]);

        _machines = httpClient.Send(request).Content.ReadFromJsonAsync<List<MachineResponse>>().Result 
            ?? throw new Exception("Machines are null.");

        _machinesHubConnection = new HubConnectionBuilder()
            .WithUrl(configuration.GetConnectionString("MachinesHub"))
            .Build();
        SetupMachinesHub();
    }

    public List<MachineDataDTO> CollectNewData()
    {
        List<MachineDataDTO> machinesData = [];

        lock(_machines)
        {
            foreach(var machine in _machines)
            {
                machinesData.AddRange(GenerateData(machine));
            }
        }

        return machinesData;
    }

    private List<MachineDataDTO> GenerateData(MachineResponse machine)
    {
        List<MachineDataDTO> machineDatas = [];
        int howMany = Random.Shared.Next(0, 3);
        
        for(int i = 0; i < howMany; ++i)
        {
            var machineData = new MachineDataDTO()
            {
                AverageMotorsSpeed = _random.NextSingle() + (float)_random.Next(10, 15),
                AverageTemperature = _random.NextSingle() + (float)_random.Next(50, 90),
                DateTime = DateTime.UtcNow,
                MachineId = machine.MachineId,
                NumberOfProcessedResources = _random.Next(5, 11),
                NumberOfSecondsToProcessResources = (float)Math.Clamp(_random.NextDouble(), 0.3, 0.5)
            };
            machineData.NumberOfSecondsToProcessResources *= machineData.NumberOfProcessedResources;
            machineDatas.Add(machineData);
        }
        return machineDatas;
    }

    private void SetupMachinesHub()
    {
        _machinesHubConnection.StartAsync().Wait();

        _machinesHubConnection.On<MachineResponse>(nameof(IMachinesHubClient.MachineAdded), (machine) =>
        {
            lock(_machines)
            {
                _machines.Add(machine);
            }
        });
        _machinesHubConnection.On<MachineDeleteRequest>(nameof(IMachinesHubClient.MachineDeleted), (machineDeleteRequest) =>
        {
            lock(_machines)
            {
                _machines.Remove(_machines.FirstOrDefault(x => x.MachineId == machineDeleteRequest.MachineId));
            }
        });
    }
}