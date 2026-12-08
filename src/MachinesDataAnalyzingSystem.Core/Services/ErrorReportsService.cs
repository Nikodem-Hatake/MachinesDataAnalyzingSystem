using MachinesDataAnalyzingSystem.Core.Domain.Entities;
using MachinesDataAnalyzingSystem.Core.Domain.RepositoryContracts;
using MachinesDataAnalyzingSystem.Core.Helpers;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.Enums;

namespace MachinesDataAnalyzingSystem.Core.Services;

public class ErrorReportsService(IErrorReportsRepository errorReportsRepository) : IErrorReportsService
{
    public async Task<Guid?> AcceptErrorReport(ErrorReportAcceptRequest errorReportAcceptRequest, Guid adminId)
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

    public async Task<Guid?> EditErrorReport(ErrorReportEditRequest errorReportEditRequest, Guid adminId)
    {
        if(errorReportEditRequest.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
        {
            return null;
        }

        return await errorReportsRepository.EditErrorReport(errorReportEditRequest.ErrorReportId, 
            errorReportEditRequest.ErrorReportStatus, errorReportEditRequest.MessageSendedBack, adminId);
    }

    public async Task<List<ErrorReportThatIsAcceptedResponse>> GetErrorReportsAcceptedByAdmin
        (Guid adminId, int howMuchToSkip, string sortBy, bool ascending)
    {
        var errorReports = sortBy switch
        {
            nameof(ErrorReportThatIsAcceptedResponse.Description) => await errorReportsRepository.GetErrorReportsAcceptedByAdmin<string>
                (adminId, howMuchToSkip, x => x.Description, ascending),
            nameof(ErrorReportThatIsAcceptedResponse.ErrorReportStatus) => await errorReportsRepository.GetErrorReportsAcceptedByAdmin
                <ErrorReportStatus>(adminId, howMuchToSkip, x => x.ErrorReportStatus, ascending),
            nameof(ErrorReportThatIsAcceptedResponse.MachineName) => await errorReportsRepository.GetErrorReportsAcceptedByAdmin<string>
                (adminId, howMuchToSkip, x => x.Machine.Name, ascending),
            nameof(ErrorReportThatIsAcceptedResponse.MessageSendedBack) => await errorReportsRepository.GetErrorReportsAcceptedByAdmin<string>
                (adminId, howMuchToSkip, x => x.MessageSendedBack, ascending),
            nameof(ErrorReportThatIsAcceptedResponse.UserEmail) => await errorReportsRepository.GetErrorReportsAcceptedByAdmin<string>
                (adminId, howMuchToSkip, x => x.User.Email, ascending),
            _ => await errorReportsRepository.GetErrorReportsAcceptedByAdmin<Guid>(adminId, howMuchToSkip, x => x.Id, ascending)
        };
        return errorReports.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList();
    }

    public async Task<List<ErrorReportForUserResponse>> GetErrorReportsForUser(Guid userId, int howMuchToSkip, string sortBy, bool ascending)
    {
        var errorReports = sortBy switch
        {
            nameof(ErrorReportForUserResponse.Description) => await errorReportsRepository.GetErrorReportsForUser<string>
                (userId, howMuchToSkip, x => x.Description, ascending),
            nameof(ErrorReportForUserResponse.ErrorReportStatus) => await errorReportsRepository.GetErrorReportsForUser
                <ErrorReportStatus>(userId, howMuchToSkip, x => x.ErrorReportStatus, ascending),
            nameof(ErrorReportForUserResponse.MachineName) => await errorReportsRepository.GetErrorReportsForUser<string>
                (userId, howMuchToSkip, x => x.Machine.Name, ascending),
            nameof(ErrorReportForUserResponse.MessageSendedBack) => await errorReportsRepository.GetErrorReportsForUser<string>
                (userId, howMuchToSkip, x => x.MessageSendedBack, ascending),
            _ => await errorReportsRepository.GetErrorReportsForUser<Guid>(userId, howMuchToSkip, x => x.Id, ascending)
        };
        return errorReports.Select(x => x.ToErrorReportForUserResponse()).ToList();
    }

    public async Task<List<ErrorReportThatIsNotAcceptedResponse>> GetErrorReportsThatAreNotAccepted
        (int howMuchToSkip, string sortBy, bool ascending)
    {
        var errorReports = sortBy switch
        {
            nameof(ErrorReportThatIsNotAcceptedResponse.Description) => await errorReportsRepository.GetErrorReportsThatAreNotAccepted<string>
                (howMuchToSkip, x => x.Description, ascending),
            nameof(ErrorReportThatIsNotAcceptedResponse.MachineName) => await errorReportsRepository.GetErrorReportsThatAreNotAccepted<string>
                (howMuchToSkip, x => x.Machine.Name, ascending),
            nameof(ErrorReportThatIsNotAcceptedResponse.UserEmail) => await errorReportsRepository.GetErrorReportsThatAreNotAccepted<string>
                (howMuchToSkip, x => x.User.Email, ascending),
            _ => await errorReportsRepository.GetErrorReportsThatAreNotAccepted<Guid>(howMuchToSkip, x => x.Id, ascending)
        };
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