using MachinesDataAnalyzingSystem.Core.Domain.Entities;
using MachinesDataAnalyzingSystem.Core.Domain.RepositoryContracts;
using MachinesDataAnalyzingSystem.Shared;
using MachinesDataAnalyzingSystem.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MachinesDataAnalyzingSystem.Infrastructure.Repositories;

public class ErrorReportsRepository(IDbContextFactory<ApplicationDbContext> dbContextFactory) : IErrorReportsRepository
{
    public async Task<Guid?> AcceptErrorReport(Guid errorReportId, Guid adminId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var errorReportToAccept = await dbContext.ErrorReports.FirstOrDefaultAsync(x => x.Id == errorReportId);
        if(errorReportToAccept is null)
        {
            return null;
        }

        errorReportToAccept.AdminId = adminId;
        errorReportToAccept.ErrorReportStatus = ErrorReportStatus.accepted;
        dbContext.ErrorReports.Update(errorReportToAccept);
        await dbContext.SaveChangesAsync();
        return errorReportToAccept.UserId;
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

    public async Task<Guid?> EditErrorReport(Guid errorReportId, ErrorReportStatus errorReportStatus, string messageSendedBack, Guid adminId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var errorReportToEdit = await dbContext.ErrorReports.FirstOrDefaultAsync(x => x.Id == errorReportId);
        if(errorReportToEdit is null || errorReportToEdit.AdminId != adminId)
        {
            return null;
        }

        errorReportToEdit.ErrorReportStatus = errorReportStatus;
        errorReportToEdit.MessageSendedBack = messageSendedBack;
        dbContext.ErrorReports.Update(errorReportToEdit);
        await dbContext.SaveChangesAsync();
        return errorReportToEdit.UserId;
    }

    public async Task<List<ErrorReport>> GetErrorReportsAcceptedByAdmin<T>(Guid adminId, int howMuchToSkip, 
        Expression<Func<ErrorReport, T>> orderBy, bool ascending)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        if(ascending)
        {
            return await dbContext.ErrorReports
                .AsNoTracking()
                .Include(x => x.Machine)
                .Include(x => x.User)
                .Where(x => x.AdminId == adminId && x.ErrorReportStatus == ErrorReportStatus.accepted)
                .OrderBy(orderBy)
                .Skip(howMuchToSkip)
                .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
                .ToListAsync();
        }
        return await dbContext.ErrorReports
            .AsNoTracking()
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId && x.ErrorReportStatus == ErrorReportStatus.accepted)
            .OrderByDescending(orderBy)
            .Skip(howMuchToSkip)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
    }

    public async Task<List<ErrorReport>> GetErrorReportsForUser<T>(Guid userId, int howMuchToSkip, 
            Expression<Func<ErrorReport, T>> orderBy, bool ascending)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        if(ascending)
        {
            return await dbContext.ErrorReports
            .AsNoTracking()
            .Include(x => x.Machine)
            .Where(x => x.UserId == userId)
            .OrderBy(orderBy)
            .Skip(howMuchToSkip)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        }
        return await dbContext.ErrorReports
            .AsNoTracking()
            .Include(x => x.Machine)
            .Where(x => x.UserId == userId)
            .OrderByDescending(orderBy)
            .Skip(howMuchToSkip)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
    }

    public async Task<List<ErrorReport>> GetErrorReportsThatAreNotAccepted<T>(int howMuchToSkip, 
        Expression<Func<ErrorReport, T>> orderBy, bool ascending)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        if(ascending)
        {
            return await dbContext.ErrorReports
                .AsNoTracking()
                .Include(x => x.Machine)
                .Include(x => x.User)
                .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
                .OrderBy(orderBy)
                .Skip(howMuchToSkip)
                .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
                .ToListAsync();
        }
        return await dbContext.ErrorReports
            .AsNoTracking()
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .OrderByDescending(orderBy)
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