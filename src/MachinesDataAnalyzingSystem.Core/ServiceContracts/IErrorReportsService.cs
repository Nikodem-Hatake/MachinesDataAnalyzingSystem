using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;

namespace MachinesDataAnalyzingSystem.Core.ServiceContracts;

public interface IErrorReportsService
{
    Task<bool> AcceptErrorReport(ErrorReportAcceptRequest errorReportAcceptRequest, Guid adminId);
    Task<bool> AddErrorReport(ErrorReportAddRequest errorReportAddRequest, Guid userId);
    Task<bool> EditErrorReport(ErrorReportEditRequest errorReportEditRequest, Guid adminId);
    Task<List<ErrorReportThatIsAcceptedResponse>> GetErrorReportsAcceptedByAdmin(Guid adminId, int howMuchToSkip);
    Task<List<ErrorReportForUserResponse>> GetErrorReportsForUser(Guid userId, int howMuchToSkip);
    Task<List<ErrorReportThatIsNotAcceptedResponse>> GetErrorReportsThatAreNotAccepted(int howMuchToSkip);
    Task<ErrorReportsCountResponse> GetTotalErrorReportsAcceptedByAdminCount(Guid adminId);
    Task<ErrorReportsCountResponse> GetTotalErrorReportsCountForUser(Guid userId);
    Task<ErrorReportsCountResponse> GetTotalErrorReportsCountThatAreNotAccepted();
}