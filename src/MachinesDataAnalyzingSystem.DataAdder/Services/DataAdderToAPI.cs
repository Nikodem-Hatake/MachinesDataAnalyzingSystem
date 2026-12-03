using MachinesDataAnalyzingSystem.DataAdder.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared;
using RabbitMQ.Client.Events;
using System.Net;
using System.Text;

namespace MachinesDataAnalyzingSystem.DataAdder.Services;

public class DataAdderToAPI(IConfiguration configuration, ILogger<DataAdderToAPI> logger, 
    IQueueDataReciever queueDataReciever) : IDataAdder
{
    public async Task AddData(object obj, BasicDeliverEventArgs eventArgs)
    {
        logger.LogInformation($"Data recieved at {DateTime.UtcNow.ToString("dd-MM-yyyy HH:mm:ss")}.");
        var message = Encoding.UTF8.GetString(eventArgs.Body.ToArray());

        using var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Post, configuration.GetConnectionString("WebAPIPostMachineDataEndpoint"));
        request.Content = new StringContent(message, mediaType: new("application/json"));
        request.Headers.Add(GlobalConstants.API_KEY_HEADER_NAME, configuration["APIKey"]);

        try
        {
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            await queueDataReciever.Channel.BasicAckAsync(eventArgs.DeliveryTag, false);
            logger.LogInformation($"Data sended to web API at {DateTime.UtcNow.ToString("dd-MM-yyyy HH:mm:ss")}.");
        }
        catch(HttpRequestException e)
        {
            if(e.StatusCode is null)
            {
                logger.LogWarning("Web API is unavailable.");
            }
            else if(e.StatusCode == HttpStatusCode.BadRequest)
            {
                logger.LogWarning("Bad request sended to WebAPI.");
            }
            else
            {
                logger.LogError($"Error when sending request to web API with status code {e.StatusCode}");
            }
        }
        catch(Exception e)
        {
            logger.LogCritical($"Error has occured when sending machine data to web API: {e.Message}");
        }
    }
}