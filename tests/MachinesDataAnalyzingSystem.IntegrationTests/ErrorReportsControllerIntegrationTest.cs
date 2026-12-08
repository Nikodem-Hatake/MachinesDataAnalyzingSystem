using AutoFixture;
using FluentAssertions;
using MachinesDataAnalyzingSystem.Core.Domain.Entities;
using MachinesDataAnalyzingSystem.Shared;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace MachinesDataAnalyzingSystem.IntegrationTests;

[TestCaseOrderer(ordererTypeName: "MachinesDataAnalyzingSystem.IntegrationTests.Orderers.AlphabeticalOrderer",
    ordererAssemblyName: "MachinesDataAnalyzingSystem.IntegrationTests")]
public class ErrorReportsControllerIntegrationTest : BaseIntegrationTest
{
    private static bool _isErrorReportsAdded = false;

    public ErrorReportsControllerIntegrationTest(WebAPIWebApplicationFactory webAPIWebApplicationFactory)
        : base(webAPIWebApplicationFactory)
    {
        if(_isErrorReportsAdded)
        {
            return;
        }

        //Fill database with some error reports.
        for(int i = 0; i < 25; ++i)
        {
            AddErrorReportToDatabase(false).Wait();
        }

        _isErrorReportsAdded = true;
    }

    public async Task<Guid> AddErrorReportToDatabase(bool isAccepted)
    {
        var errorReport = _fixture.Create<ErrorReport>();
        errorReport.MachineId = await GetValidMachineId();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        await GetValidTestUserAuthenticationResponse(); //Ensures that user is created.
        errorReport.UserId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        if(isAccepted)
        {
            await GetValidTestUserAuthenticationResponse(); //Ensures that user is created.
            errorReport.AdminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
            errorReport.ErrorReportStatus = ErrorReportStatus.accepted;
        }
        else
        {
            errorReport.AdminId = null;
            errorReport.ErrorReportStatus = ErrorReportStatus.waitingForAcceptation;
        }

        if(await dbContext.ErrorReports.ContainsAsync(errorReport))
        {
            return errorReport.Id;
        }

        await dbContext.ErrorReports.AddAsync(errorReport);
        await dbContext.SaveChangesAsync();
        return errorReport.Id;
    }

    public async Task<Guid> GetValidMachineId()
    {
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        return (await dbContext.Machines.FirstAsync()).Id;
    }

    #region GetErrorReportsAcceptedByAdmin

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByIdAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/0/_/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderBy(x => x.Id)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByIdDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/0/_/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderByDescending(x => x.Id)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByDescriptionAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.Description)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderBy(x => x.Description)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByDescriptionDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.Description)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderByDescending(x => x.Description)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByErrorReportStatusAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.ErrorReportStatus)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderBy(x => x.ErrorReportStatus)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByErrorReportStatusDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.ErrorReportStatus)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderByDescending(x => x.ErrorReportStatus)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByMachineNameAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.MachineName)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderBy(x => x.Machine.Name)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByMachineNameDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.MachineName)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderByDescending(x => x.Machine.Name)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByMessageSendedBackAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.MessageSendedBack)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderBy(x => x.MessageSendedBack)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByMessageSendedBackDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.MessageSendedBack)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderByDescending(x => x.MessageSendedBack)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByUserEmailAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.UserEmail)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderBy(x => x.User.Email)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsOrderedByUserEmailDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/accepted/0/{
            nameof(ErrorReportThatIsAcceptedResponse.UserEmail)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.AdminId == adminId)
            .OrderByDescending(x => x.User.Email)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/0/_/True");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/0/_/True");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnForbiddenStatusCodeForJWTTokenWithoutAdminRole()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/0/_/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion
    #region GetErrorReportsForUser

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByIdAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/0/_/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Id)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByIdDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/0/_/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Id)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByDescriptionAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/forUser/0/{
            nameof(ErrorReportForUserResponse.Description)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Description)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByDescriptionDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/forUser/0/{
            nameof(ErrorReportForUserResponse.Description)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Description)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByErrorReportStatusAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/forUser/0/{
            nameof(ErrorReportForUserResponse.ErrorReportStatus)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.ErrorReportStatus)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByErrorReportStatusDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/forUser/0/{
            nameof(ErrorReportForUserResponse.ErrorReportStatus)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.ErrorReportStatus)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByMachineNameAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/forUser/0/{
            nameof(ErrorReportForUserResponse.MachineName)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Machine.Name)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByMachineNameDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/forUser/0/{
            nameof(ErrorReportForUserResponse.MachineName)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Machine.Name)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByMessageSendedBackAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/forUser/0/{
            nameof(ErrorReportForUserResponse.MessageSendedBack)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.MessageSendedBack)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsOrderedByMessageSendedBackDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/forUser/0/{
            nameof(ErrorReportForUserResponse.MessageSendedBack)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.MessageSendedBack)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/0/_/True");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/0/_/True");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region GetErrorReportsThatAreNotAccepted

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsOrderedByIdAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/0/_/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsNotAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .OrderBy(x => x.Id)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsOrderedByIdDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/0/_/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsNotAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .OrderByDescending(x => x.Id)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsOrderedByDescriptionAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/notAccepted/0/{
            nameof(ErrorReportThatIsNotAcceptedResponse.Description)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsNotAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .OrderBy(x => x.Description)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsOrderedByDescriptionDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/notAccepted/0/{
            nameof(ErrorReportThatIsNotAcceptedResponse.Description)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsNotAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .OrderByDescending(x => x.Description)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsOrderedByMachineNameAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/notAccepted/0/{
            nameof(ErrorReportThatIsNotAcceptedResponse.MachineName)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsNotAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .OrderBy(x => x.Machine.Name)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsOrderedByMachineNameDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/notAccepted/0/{
            nameof(ErrorReportThatIsNotAcceptedResponse.MachineName)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsNotAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .OrderByDescending(x => x.Machine.Name)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsOrderedByUserEmailAscendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/notAccepted/0/{
            nameof(ErrorReportThatIsNotAcceptedResponse.UserEmail)}/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsNotAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .OrderBy(x => x.User.Email)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsOrderedByUserEmailDescendingForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/errorReports/notAccepted/0/{
            nameof(ErrorReportThatIsNotAcceptedResponse.UserEmail)}/False");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsNotAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReportsFromDB = await dbContext.ErrorReports
            .Include(x => x.Machine)
            .Include(x => x.User)
            .Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .OrderByDescending(x => x.User.Email)
            .Skip(0)
            .Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE)
            .ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/0/_/True");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/0/_/True");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnForbiddenStatusCodeForJWTTokenWithoutAdminRole()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/0/_/True");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion
    #region GetTotalErrorReportsAcceptedByAdminCount

    [Fact]
    public async Task GetTotalErrorReportsAcceptedByAdminCountShouldReturnErrorReportsCountForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/count");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var count = await response.Content.ReadFromJsonAsync<ErrorReportsCountResponse>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var countFromDB = await dbContext.ErrorReports.LongCountAsync(x => x.AdminId == adminId);
        count.Count.Should().Be(countFromDB);
    }

    [Fact]
    public async Task GetTotalErrorReportsAcceptedByAdminCountShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/count");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetTotalErrorReportsAcceptedByAdminCountShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/count");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetTotalErrorReportsAcceptedByAdminCountShouldReturnForbiddenStatusCodeForJWTTokenWithoutAdminRole()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/count");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion
    #region GetTotalErrorReportsCountForUser

    [Fact]
    public async Task GetTotalErrorReportsCountForUserShouldReturnErrorReportsCountForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/count");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var count = await response.Content.ReadFromJsonAsync<ErrorReportsCountResponse>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var countFromDB = await dbContext.ErrorReports.LongCountAsync(x => x.UserId == userId);
        count.Count.Should().Be(countFromDB);
    }

    [Fact]
    public async Task GetTotalErrorReportsCountForUserShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/count");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetTotalErrorReportsCountForUserShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/count");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region GetTotalErrorReportsCountThatAreNotAccepted

    [Fact]
    public async Task GetTotalErrorReportsCountThatAreNotAcceptedShouldReturnErrorReportsCountForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/count");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var count = await response.Content.ReadFromJsonAsync<ErrorReportsCountResponse>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var countFromDB = await dbContext.ErrorReports.LongCountAsync(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation);
        count.Count.Should().Be(countFromDB);
    }

    [Fact]
    public async Task GetTotalErrorReportsCountThatAreNotAcceptedShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/count");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetTotalErrorReportsCountThatAreNotAcceptedShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/count");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetTotalErrorReportsCountThatAreNotAcceptedShouldReturnForbiddenStatusCodeForJWTTokenWithoutAdminRole()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/count");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion
    #region PostErrorReport

    [Fact]
    public async Task PostErrorReportShouldAddErrorReportToDatabaseForCorrectRequest()
    {
        var description = nameof(PostErrorReportShouldAddErrorReportToDatabaseForCorrectRequest) + _fixture.Create<string>();
        var machineId = await GetValidMachineId();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create<ErrorReportAddRequest>(new()
        {
            Description = description,
            MachineId = machineId
        });

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorRepot = await dbContext.ErrorReports.FirstOrDefaultAsync(x => x.Description == description && x.MachineId == machineId);
        errorRepot.Should().NotBeNull();
        errorRepot.Description.Should().Be(description);
        errorRepot.MachineId.Should().Be(machineId);
        errorRepot.UserId.Should().Be((await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id);
        errorRepot.ErrorReportStatus.Should().Be(ErrorReportStatus.waitingForAcceptation);
    }

    [Fact]
    public async Task PostErrorReportShouldReturnBadRequestStatusCodeForInvalidDescriptionWithoutAddingErrorReportToDatabase()
    {
        var description = "PostError";
        var machineId = await GetValidMachineId();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create<ErrorReportAddRequest>(new()
        {
            Description = description,
            MachineId = machineId
        });

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorRepot = await dbContext.ErrorReports.FirstOrDefaultAsync(x => x.Description == description 
            && x.MachineId == machineId && x.UserId == userId);
        errorRepot.Should().BeNull();
    }

    [Fact]
    public async Task PostErrorReportShouldReturnBadRequestStatusCodeForInvalidMachineIdWithoutAddingErrorReportToDatabase()
    {
        var description = nameof(PostErrorReportShouldAddErrorReportToDatabaseForCorrectRequest) + _fixture.Create<string>();
        var machineId = _fixture.Create<Guid>();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create<ErrorReportAddRequest>(new()
        {
            Description = description,
            MachineId = machineId
        });

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorRepot = await dbContext.ErrorReports.FirstOrDefaultAsync(x => x.Description == description 
            && x.MachineId == machineId && x.UserId == userId);
        errorRepot.Should().BeNull();
    }

    [Fact]
    public async Task PostErrorReportShouldReturnUnsupportedMediaTypeStatusCodeForNoBodyInRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task PostErrorReportShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/errorReports");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PostErrorReportShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region PutAcceptErrorReport

    [Fact]
    public async Task PutAcceptErrorReportShouldAcceptErrorReportForCorrectRequest()
    {
        var errorReportId = await AddErrorReportToDatabase(false);
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports/accept");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create<ErrorReportAcceptRequest>(new()
        {
            ErrorReportId = errorReportId,
        });

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReport = await dbContext.ErrorReports.FirstOrDefaultAsync(x => x.Id == errorReportId);
        errorReport.Should().NotBeNull();
        errorReport.ErrorReportStatus.Should().Be(ErrorReportStatus.accepted);
        errorReport.Id.Should().Be(errorReportId);
        errorReport.AdminId.Should().Be(adminId);
    }

    [Fact]
    public async Task PutAcceptErrorReportShouldReturnBadRequestStatusCodeForInvalidErrorReportId()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports/accept");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create<ErrorReportAcceptRequest>(new()
        {
            ErrorReportId = _fixture.Create<Guid>(),
        });

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutAcceptErrorReportShouldReturnUnsupportedMediaTypeStatusCodeForEmptyBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports/accept");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task PutAcceptErrorReportShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports/accept");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PutAcceptErrorReportShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports/accept");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PutAcceptErrorReportShouldReturnForbiddenStatusCodeForJWTTokenWithoutAdminRole()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports/accept");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion
    #region PutEditErrorReport

    [Fact]
    public async Task PutEditErrorReportShouldEditErrorReportInDatabaseForCorrectRequest()
    {
        var errorReportId = await AddErrorReportToDatabase(true);
        var messageSendedBack = nameof(PutEditErrorReportShouldEditErrorReportInDatabaseForCorrectRequest) + _fixture.Create<string>();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create<ErrorReportEditRequest>(new()
        {
            ErrorReportId = errorReportId,
            ErrorReportStatus = ErrorReportStatus.finished,
            MessageSendedBack = messageSendedBack
        });

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReport = await dbContext.ErrorReports.FirstAsync(x => x.Id == errorReportId);
        errorReport.MessageSendedBack.Should().Be(messageSendedBack);
        errorReport.ErrorReportStatus.Should().Be(ErrorReportStatus.finished);
    }

    [Fact]
    public async Task PutEditErrorReportShouldReturnBadRequestStatusCodeForInvalidMessageSendedBackWithoutEditingErrorReportInDatabase()
    {
        var errorReportId = await AddErrorReportToDatabase(true);
        var messageSendedBack = new string('A', 5001);
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create<ErrorReportEditRequest>(new()
        {
            ErrorReportId = errorReportId,
            ErrorReportStatus = ErrorReportStatus.finished,
            MessageSendedBack = messageSendedBack
        });

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReport = await dbContext.ErrorReports.FirstAsync(x => x.Id == errorReportId);
        errorReport.MessageSendedBack.Should().NotBe(messageSendedBack);
        errorReport.ErrorReportStatus.Should().NotBe(ErrorReportStatus.finished);
    }

    [Fact]
    public async Task PutEditErrorReportShouldReturnBadRequestStatusCodeForInvalidErrorReportStatusWithoutEditingErrorReportInDatabase()
    {
        var errorReportId = await AddErrorReportToDatabase(true);
        var messageSendedBack = 
            nameof(PutEditErrorReportShouldReturnBadRequestStatusCodeForInvalidErrorReportStatusWithoutEditingErrorReportInDatabase)
            + _fixture.Create<string>();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create<ErrorReportEditRequest>(new()
        {
            ErrorReportId = errorReportId,
            ErrorReportStatus = ErrorReportStatus.waitingForAcceptation,
            MessageSendedBack = messageSendedBack
        });

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReport = await dbContext.ErrorReports.FirstAsync(x => x.Id == errorReportId);
        errorReport.MessageSendedBack.Should().NotBe(messageSendedBack);
    }

    [Fact]
    public async Task PutEditErrorReportShouldReturnUnsupportedMediaTypeStatusCodeForEmptyBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task PutEditErrorReportShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PutEditErrorReportShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PutEditErrorReportShouldReturnForbiddenStatusCodeForJWTTokenWithoutAdminRole()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/errorReports");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion
}