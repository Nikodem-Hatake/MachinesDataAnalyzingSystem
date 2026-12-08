namespace MachinesDataAnalyzingSystem.ClientWebApp.Components.Pages;

public partial class ReportError
{
    private bool _isFirstRender = false;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        _isFirstRender = firstRender;
        if(!firstRender)
        {
            return;
        }
    }
}