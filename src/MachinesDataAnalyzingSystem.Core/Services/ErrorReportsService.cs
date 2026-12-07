using MachinesDataAnalyzingSystem.Core.Domain.Entities;
using MachinesDataAnalyzingSystem.Core.Domain.RepositoryContracts;
using MachinesDataAnalyzingSystem.Core.Helpers;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.Enums;

namespace MachinesDataAnalyzingSystem.Core.Services;

public class ErrorReportsService(IErrorReportsRepository errorReportsRepository) : IErrorReportsService
{
    public async Task<bool> AcceptErrorReport(ErrorReportAcceptRequest errorReportAcceptRequest, Guid adminId)
    {
        return await errorReportsRepository.AcceptErrorReport(errorReportAcceptRequest.ErrorReportId, adminId);
    }

    public async Task<bool> AddErrorReport(ErrorReportAddRequest errorReportAddRequest, Guid userId)
    {
        var errorReport = new ErrorReport()
        {
            AdminId = null,
            Description = errorReportAddRequest.Description,
            ErrorReportStatus = ErrorReportStatus.waitingForAcceptation,
            Id = Guid.NewGuid(),
            MachineId = errorReportAddRequest.MachineId,
            MessageSendedBack = null,
            UserId = userId
        };
        try
        {
            ValidationHelper.ModelValidation(errorReport);
        }
        catch(Exception)
        {
            return false;
        }

        return await errorReportsRepository.AddErrorReport(errorReport);
    }

    public async Task<bool> EditErrorReport(ErrorReportEditRequest errorReportEditRequest, Guid adminId)
    {
        if(errorReportEditRequest.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
        {
            return false;
        }

        return await errorReportsRepository.EditErrorReport(errorReportEditRequest.ErrorReportId, 
            errorReportEditRequest.ErrorReportStatus, errorReportEditRequest.MessageSendedBack, adminId);
    }

    public async Task<List<ErrorReportThatIsAcceptedResponse>> GetErrorReportsAcceptedByAdmin(Guid adminId, int howMuchToSkip)
    {
        var errorReports = await errorReportsRepository.GetErrorReportsAcceptedByAdmin(adminId, howMuchToSkip);
        return errorReports.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList();
    }

    public async Task<List<ErrorReportForUserResponse>> GetErrorReportsForUser(Guid userId, int howMuchToSkip)
    {
        var errorReports = await errorReportsRepository.GetErrorReportsForUser(userId, howMuchToSkip);
        return errorReports.Select(x => x.ToErrorReportForUserResponse()).ToList();
    }

    public async Task<List<ErrorReportThatIsNotAcceptedResponse>> GetErrorReportsThatAreNotAccepted(int howMuchToSkip)
    {
        var errorReports = await errorReportsRepository.GetErrorReportsThatAreNotAccepted(howMuchToSkip);
        return errorReports.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList();
    }

    public async Task<ErrorReportsCountResponse> GetTotalErrorReportsAcceptedByAdminCount(Guid adminId)
    {
        return new()
        {
            Count = await errorReportsRepository.GetTotalErrorReportsAcceptedByAdminCount(adminId)
        };
    }

    public async Task<ErrorReportsCountResponse> GetTotalErrorReportsCountForUser(Guid userId)
    {
        return new()
        {
            Count = await errorReportsRepository.GetTotalErrorReportsCountForUser(userId)
        };
    }

    public async Task<ErrorReportsCountResponse> GetTotalErrorReportsCountThatAreNotAccepted()
    {
        return new()
        {
            Count = await errorReportsRepository.GetTotalErrorReportsCountThatAreNotAccepted()
        };
    }
}