using MachinesDataAnalyzingSystem.Core.Domain.Entities;
using MachinesDataAnalyzingSystem.Shared.Enums;
using System.Linq.Expressions;

namespace MachinesDataAnalyzingSystem.Core.Domain.RepositoryContracts;

public interface IErrorReportsRepository
{
    Task<Guid?> AcceptErrorReport(Guid errorReportId, Guid adminId);
    Task<bool> AddErrorReport(ErrorReport errorReport);
    Task<Guid?> EditErrorReport(Guid errorReportId, ErrorReportStatus errorReportStatus, string messageSendedBack, Guid adminId);
    Task<List<ErrorReport>> GetErrorReportsAcceptedByAdmin<T>(Guid adminId, int howMuchToSkip, 
        Expression<Func<ErrorReport, T>> orderBy, bool ascending);
    Task<List<ErrorReport>> GetErrorReportsForUser<T>(Guid userId, int howMuchToSkip, 
        Expression<Func<ErrorReport, T>> orderBy, bool ascending);
    Task<List<ErrorReport>> GetErrorReportsThatAreNotAccepted<T>(int howMuchToSkip, 
        Expression<Func<ErrorReport, T>> orderBy, bool ascending);
    Task<long> GetTotalErrorReportsAcceptedByAdminCount(Guid adminId);
    Task<long> GetTotalErrorReportsCountForUser(Guid userId);
    Task<long> GetTotalErrorReportsCountThatAreNotAccepted();
}