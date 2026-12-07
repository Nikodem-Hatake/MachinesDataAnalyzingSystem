using MachinesDataAnalyzingSystem.Core.Domain.Entities;
using MachinesDataAnalyzingSystem.Core.Domain.RepositoryContracts;
using MachinesDataAnalyzingSystem.Shared;
using MachinesDataAnalyzingSystem.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace MachinesDataAnalyzingSystem.Infrastructure.Repositories;

public class ErrorReportsRepository(IDbContextFactory<ApplicationDbContext> dbContextFactory) : IErrorReportsRepository
{
    public async Task<bool> AcceptErrorReport(Guid errorReportId, Guid adminId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var errorReport = await dbContext.ErrorReports.FirstOrDefaultAsync(x => x.Id == errorReportId);
        if(errorReport is null)
        {
            return false;
        }

        errorReport.AdminId = adminId;
        errorReport.ErrorReportStatus = ErrorReportStatus.accepted;
        dbContext.ErrorReports.Update(errorReport);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AddErrorReport(ErrorReport errorReport)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        if(!await dbContext.Machines.AnyAsync(x => x.Id == errorReport.MachineId))
        {
            return false;
        }

        await dbContext.ErrorReports.AddAsync(errorReport);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EditErrorReport(Guid errorReportId, ErrorReportStatus errorReportStatus, string messageSendedBack, Guid adminId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var errorReportToEdit = await dbContext.ErrorReports.FirstOrDefaultAsync(x => x.Id == errorReportId);
        if(errorReportToEdit is null || errorReportToEdit.AdminId != adminId)
        {
            return false;
        }

        errorReportToEdit.ErrorReportStatus = errorReportStatus;
        errorReportToEdit.MessageSendedBack = messageSendedBack;
        dbContext.ErrorReports.Update(errorReportToEdit);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<List<ErrorReport>> GetErrorReportsAcceptedByAdmin(Guid adminId, int howMuchToSkip)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.ErrorReports.Where(x => x.AdminId == adminId && x.ErrorReportStatus == ErrorReportStatus.accepted)
            .Skip(howMuchToSkip)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
    }

    public async Task<List<ErrorReport>> GetErrorReportsForUser(Guid userId, int howMuchToSkip)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.ErrorReports.Where(x => x.UserId == userId)
            .Skip(howMuchToSkip)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
    }

    public async Task<List<ErrorReport>> GetErrorReportsThatAreNotAccepted(int howMuchToSkip)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.ErrorReports.Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .Skip(howMuchToSkip)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
    }

    public async Task<long> GetTotalErrorReportsAcceptedByAdminCount(Guid adminId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.ErrorReports.LongCountAsync(x => x.AdminId == adminId && x.ErrorReportStatus == ErrorReportStatus.accepted);
    }

    public async Task<long> GetTotalErrorReportsCountForUser(Guid userId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.ErrorReports.LongCountAsync(x => x.UserId == userId);
    }

    public async Task<long> GetTotalErrorReportsCountThatAreNotAccepted()
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.ErrorReports.LongCountAsync(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation);
    }
}