using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;

namespace MachinesDataAnalyzingSystem.Core.ServiceContracts;

public interface IErrorReportsService
{
    Task<Guid?> AcceptErrorReport(ErrorReportAcceptRequest errorReportAcceptRequest, Guid adminId);
    Task<bool> AddErrorReport(ErrorReportAddRequest errorReportAddRequest, Guid userId);
    Task<Guid?> EditErrorReport(ErrorReportEditRequest errorReportEditRequest, Guid adminId);
    Task<List<ErrorReportThatIsAcceptedResponse>> GetErrorReportsAcceptedByAdmin(Guid adminId, int howMuchToSkip, string sortBy, bool ascending);
    Task<List<ErrorReportForUserResponse>> GetErrorReportsForUser(Guid userId, int howMuchToSkip, string sortBy, bool ascending);
    Task<List<ErrorReportThatIsNotAcceptedResponse>> GetErrorReportsThatAreNotAccepted(int howMuchToSkip, string sortBy, bool ascending);
    Task<ErrorReportsCountResponse> GetTotalErrorReportsAcceptedByAdminCount(Guid adminId);
    Task<ErrorReportsCountResponse> GetTotalErrorReportsCountForUser(Guid userId);
    Task<ErrorReportsCountResponse> GetTotalErrorReportsCountThatAreNotAccepted();
}