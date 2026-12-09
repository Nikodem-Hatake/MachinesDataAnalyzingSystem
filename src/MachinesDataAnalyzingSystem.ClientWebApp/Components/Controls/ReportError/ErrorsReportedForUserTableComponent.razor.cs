using MachinesDataAnalyzingSystem.ClientWebApp.Components.Dialogs;
using MachinesDataAnalyzingSystem.ClientWebApp.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.HubClients;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;
using MudBlazor;
using System.Net;

namespace MachinesDataAnalyzingSystem.ClientWebApp.Components.Controls.ReportError;

public partial class ErrorsReportedForUserTableComponent(ISnackbar snackbar, IDialogService dialogService,
    NavigationManager navigationManager, IWebAPIService webAPIService, IConfiguration configuration, IJSRuntime JSRuntime) : IAsyncDisposable
{
    private HubConnection _errorReportsForUserHubConnection;
    private ErrorReportsCountResponse _errorReportsCount;
    private IEnumerable<ErrorReportForUserResponse> _pagedData;
    private MudTable<ErrorReportForUserResponse> _table;

    public async ValueTask DisposeAsync()
    {
        if(_errorReportsForUserHubConnection is not null)
        {
            await _errorReportsForUserHubConnection.DisposeAsync();
        }
    }

    private async Task<string> GetJWTToken()
    {
        return await JSRuntime.InvokeAsync<string>("localStorage.getItem", "JWTToken");
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if(!firstRender)
        {
            return;
        }

        _errorReportsForUserHubConnection = new HubConnectionBuilder()
            .WithUrl(configuration.GetConnectionString("WebAPI") + "/hubs/errorReportsForUser", 
            options => options.AccessTokenProvider = GetJWTToken)
            .Build();
        try
        {
            if(await webAPIService.IsJWTTokenExpired())
            {
                await webAPIService.GetNewJWTToken();
            }
            await _errorReportsForUserHubConnection.StartAsync();
        }
        catch(HttpRequestException e)
        {
            if(e.StatusCode is null)
            {
                snackbar.Add("Server is unavailable. Please try later.", Severity.Error);
            }
            else if(e.StatusCode == HttpStatusCode.Unauthorized)
            {
                navigationManager.NavigateTo("/Logout");
            }
            else
            {
                snackbar.Add($"HTTP error with status code: {e.StatusCode.ToString()}", Severity.Error);
            }
        }
        catch(Exception e)
        {
            snackbar.Add($"Error has occured: {e.Message}", Severity.Error);
        }
        SetHubConnectionMethods();
    }

    private async Task ReportError()
    {
        var dialog = await dialogService.ShowAsync<ReportErrorDialogComponent>();
        var result = await dialog.Result;
        if(result is null || result.Canceled)
        {
            return;
        }

        InvokeAsync(_table.ReloadServerData);
    }

    private async Task<TableData<ErrorReportForUserResponse>> ServerReload(TableState state, CancellationToken token)
    {
        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Get, $"/api/errorReports/forUser/{
                state.Page * GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE}/{
                (state.SortDirection == SortDirection.None ? "_" : state.SortLabel)}/{
                (state.SortDirection == SortDirection.Ascending ? true.ToString() : false.ToString())}");
            response.EnsureSuccessStatusCode();
            _pagedData = await response.Content.ReadFromJsonAsync<IEnumerable<ErrorReportForUserResponse>>();

            response = await webAPIService.SendAsync(HttpMethod.Get, "/api/errorReports/forUser/count");
            response.EnsureSuccessStatusCode();
            _errorReportsCount = await response.Content.ReadFromJsonAsync<ErrorReportsCountResponse>();
        }
        catch(HttpRequestException e)
        {
            if(e.StatusCode is null)
            {
                snackbar.Add("Server is unavailable. Please try later.", Severity.Error);
            }
            else if(e.StatusCode == HttpStatusCode.Unauthorized)
            {
                navigationManager.NavigateTo("/Logout");
            }
            else
            {
                snackbar.Add($"HTTP error with status code: {e.StatusCode.ToString()}", Severity.Error);
            }

            return new()
            {
                Items = [],
                TotalItems = 0
            };
        }

        return new()
        {
            Items = _pagedData,
            TotalItems = ((int)_errorReportsCount.Count)
        };
    }

    private void SetHubConnectionMethods()
    {
        _errorReportsForUserHubConnection.On(nameof(IErrorReportsForUserHubClient.ErrorReportUpdated), () =>
        {
            InvokeAsync(_table.ReloadServerData);
        });
    }
}