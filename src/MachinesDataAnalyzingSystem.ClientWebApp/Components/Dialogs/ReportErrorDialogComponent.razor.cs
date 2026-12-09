using MachinesDataAnalyzingSystem.ClientWebApp.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.DTO.Machines;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MachinesDataAnalyzingSystem.ClientWebApp.Components.Dialogs;

public partial class ReportErrorDialogComponent(IWebAPIService webAPIService, ISnackbar snackbar)
{
    private string _description = string.Empty;
    private List<MachineResponse> _machines = [];
    [CascadingParameter]
    public IMudDialogInstance MudDialog { get; set; }
    private MachineResponse _selectedMachine;

    private void Cancel()
    {
        MudDialog.Cancel();
    }

    private bool IsDescriptionValid()
    {
        if(string.IsNullOrEmpty(_description) || _description.Length < 10 || _description.Length > 2500)
        {
            return false;
        }
        return true;
    }

    private async Task ReportError()
    {
        if(_selectedMachine is null)
        {
            snackbar.Add("Machine is not selected.", Severity.Warning);
            return;
        }
        else if(!IsDescriptionValid())
        {
            snackbar.Add("Description should have between 10 and 2500 characters.", Severity.Warning);
            return;
        }

        try
        {
            var response = await webAPIService.SendAsync<ErrorReportAddRequest>(HttpMethod.Post, "/api/errorReports", new()
            {
                Description = _description,
                MachineId = _selectedMachine.MachineId
            });
            response.EnsureSuccessStatusCode();
        }
        catch(Exception e)
        {
            snackbar.Add($"Error has occured: {e.Message}", Severity.Error);
            MudDialog.Cancel();
            return;
        }
        MudDialog.Close();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if(!firstRender)
        {
            return;
        }

        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Get, "/api/machines");
            response.EnsureSuccessStatusCode();
            _machines = await response.Content.ReadFromJsonAsync<List<MachineResponse>>();
            StateHasChanged();
        }
        catch(HttpRequestException e)
        {
            MudDialog.Close();
        }
    }
}