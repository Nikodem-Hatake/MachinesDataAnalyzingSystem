using MachinesDataAnalyzingSystem.Core.Domain.Entities;
using MachinesDataAnalyzingSystem.Shared.Enums;

namespace MachinesDataAnalyzingSystem.Core.Domain.RepositoryContracts;

public interface IErrorReportsRepository
{
    Task<bool> AcceptErrorReport(Guid errorReportId, Guid adminId);
    Task<bool> AddErrorReport(ErrorReport errorReport);
    Task<bool> EditErrorReport(Guid errorReportId, ErrorReportStatus errorReportStatus, string messageSendedBack, Guid adminId);
    Task<List<ErrorReport>> GetErrorReportsAcceptedByAdmin(Guid adminId, int howMuchToSkip);
    Task<List<ErrorReport>> GetErrorReportsForUser(Guid userId, int howMuchToSkip);
    Task<List<ErrorReport>> GetErrorReportsThatAreNotAccepted(int howMuchToSkip);
    Task<long> GetTotalErrorReportsAcceptedByAdminCount(Guid adminId);
    Task<long> GetTotalErrorReportsCountForUser(Guid userId);
    Task<long> GetTotalErrorReportsCountThatAreNotAccepted();
}