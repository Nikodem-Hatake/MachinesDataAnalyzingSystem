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
public class ErrorReportsControllerIntegrationTest(WebAPIWebApplicationFactory webAPIWebApplicationFactory)
    : BaseIntegrationTest(webAPIWebApplicationFactory)
{
    public async Task<Guid> AddUnacceptedErrorReportToDatabase()
    {
        var errorReport = _fixture.Create<ErrorReport>();
        errorReport.ErrorReportStatus = ErrorReportStatus.waitingForAcceptation;
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        await GetValidTestAdminAuthenticationResponse();    //Ensures that admin user is created.
        errorReport.AdminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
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
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/0");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var adminId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_ADMIN_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports.Where(x => x.AdminId == adminId)
            .Skip(0).Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE).ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/0");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/0");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnForbiddenStatusCodeForJWTTokenWithoutAdminRole()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/accepted/0");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion
    #region GetErrorReportsForUser

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/0");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportForUserResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var userId = (await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL)).Id;
        var errorReportsFromDB = await dbContext.ErrorReports.Where(x => x.UserId == userId)
            .Skip(0).Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE).ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/0");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/forUser/0");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region GetErrorReportsThatAreNotAccepted

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/0");
        request.Headers.Authorization = new("Bearer", (await GetValidTestAdminAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var errorReports = await response.Content.ReadFromJsonAsync<List<ErrorReportThatIsNotAcceptedResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var errorReportsFromDB = await dbContext.ErrorReports.Where(x => x.ErrorReportStatus == ErrorReportStatus.waitingForAcceptation)
            .Skip(0).Take(GlobalConstants.HOW_MANY_ERROR_REPORTS_TO_TAKE).ToListAsync();
        errorReportsFromDB.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReports);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnUnauthorizedStatusCodeForNoAuthorization()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/0");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/0");
        request.Headers.Authorization = new("Bearer", "");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnForbiddenStatusCodeForJWTTokenWithoutAdminRole()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/errorReports/notAccepted/0");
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
        var errorReportId = await AddUnacceptedErrorReportToDatabase();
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
        var errorReportId = await AddUnacceptedErrorReportToDatabase();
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
        var errorReportId = await AddUnacceptedErrorReportToDatabase();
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
        var errorReportId = await AddUnacceptedErrorReportToDatabase();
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