using AutoFixture;
using FluentAssertions;
using MachinesDataAnalyzingSystem.Core.Domain.Entities;
using MachinesDataAnalyzingSystem.Core.Domain.RepositoryContracts;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Core.Services;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.Enums;
using Moq;
using System.Linq.Expressions;

namespace MachinesDataAnalyzingSystem.ServiceTests;

public class ErrorReportsServiceTest
{
    private const string CORRECT_ERROR_REPORT_DESCRIPTION = "Example description.";
    private readonly Mock<IErrorReportsRepository> _errorReportsRepositoryMock = new();
    private readonly IErrorReportsService _errorReportsService;
    private readonly Fixture _fixture = new();

    public ErrorReportsServiceTest()
    {
        _errorReportsService = new ErrorReportsService(_errorReportsRepositoryMock.Object);
    }

    #region AcceptErrorReport

    [Fact]
    public async Task AcceptErrorReportShouldReturnTrueWhenErrorReportIsAcceptedInRepository()
    {
        _errorReportsRepositoryMock.Setup(x => x.AcceptErrorReport(It.IsAny<Guid>(), It.IsAny<Guid>()))
            .ReturnsAsync(_fixture.Create<Guid>());

        var result = await _errorReportsService.AcceptErrorReport(_fixture.Create<ErrorReportAcceptRequest>(), _fixture.Create<Guid>());

        result.Should().NotBeNull();
    }

    [Fact]
    public async Task AcceptErrorReportShouldReturnFalseWhenErrorReportIsNotAcceptedInRepository()
    {
        _errorReportsRepositoryMock.Setup(x => x.AcceptErrorReport(It.IsAny<Guid>(), It.IsAny<Guid>()))
            .ReturnsAsync(value: null);

        var result = await _errorReportsService.AcceptErrorReport(_fixture.Create<ErrorReportAcceptRequest>(), _fixture.Create<Guid>());

        result.Should().BeNull();
    }

    #endregion
    #region AddErrorReport

    [Fact]
    public async Task AddErrorReportShouldReturnTrueForCorrectParameters()
    {
        _errorReportsRepositoryMock.Setup(x => x.AddErrorReport(It.IsAny<ErrorReport>()))
            .ReturnsAsync(true);
        var request = _fixture.Build<ErrorReportAddRequest>()
            .With(x => x.Description, CORRECT_ERROR_REPORT_DESCRIPTION)
            .Create();

        var result = await _errorReportsService.AddErrorReport(request, _fixture.Create<Guid>());

        result.Should().BeTrue();
    }

    [Fact]
    public async Task AddErrorReportShouldReturnFalseWhenErrorReportDescriptionIsEmpty()
    {
        _errorReportsRepositoryMock.Setup(x => x.AddErrorReport(It.IsAny<ErrorReport>()))
            .ReturnsAsync(true);
        var request = _fixture.Build<ErrorReportAddRequest>()
            .With(x => x.Description, value: string.Empty)
            .Create();

        var result = await _errorReportsService.AddErrorReport(request, _fixture.Create<Guid>());

        result.Should().BeFalse();
    }

    [Fact]
    public async Task AddErrorReportShouldReturnFalseWhenErrorReportDescriptionIsNull()
    {
        _errorReportsRepositoryMock.Setup(x => x.AddErrorReport(It.IsAny<ErrorReport>()))
            .ReturnsAsync(true);
        var request = _fixture.Build<ErrorReportAddRequest>()
            .With(x => x.Description, value: null)
            .Create();

        var result = await _errorReportsService.AddErrorReport(request, _fixture.Create<Guid>());

        result.Should().BeFalse();
    }

    [Fact]
    public async Task AddErrorReportShouldReturnFalseWhenErrorReportIsNotAddedInRepository()
    {
        _errorReportsRepositoryMock.Setup(x => x.AddErrorReport(It.IsAny<ErrorReport>()))
            .ReturnsAsync(false);
        var request = _fixture.Build<ErrorReportAddRequest>()
            .With(x => x.Description, CORRECT_ERROR_REPORT_DESCRIPTION)
            .Create();

        var result = await _errorReportsService.AddErrorReport(request, _fixture.Create<Guid>());

        result.Should().BeFalse();
    }

    #endregion
    #region EditErrorReport

    [Fact]
    public async Task EditErrorReportShouldReturnTrueWhenErrorReportIsEditedInRepository()
    {
        _errorReportsRepositoryMock.Setup(x => x.EditErrorReport(It.IsAny<Guid>(), It.IsAny<ErrorReportStatus>(),
            It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(_fixture.Create<Guid>());

        var result = await _errorReportsService.EditErrorReport(_fixture.Build<ErrorReportEditRequest>()
            .With(x => x.ErrorReportStatus, ErrorReportStatus.accepted)
            .Create(), _fixture.Create<Guid>());

        result.Should().NotBeNull();
    }

    [Fact]
    public async Task EditErrorReportShouldReturnFalseWhenErrorReportStatusIsWaitingForAcceptation()
    {
        _errorReportsRepositoryMock.Setup(x => x.EditErrorReport(It.IsAny<Guid>(), It.IsAny<ErrorReportStatus>(),
            It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(_fixture.Create<Guid>());

        var result = await _errorReportsService.EditErrorReport(_fixture.Build<ErrorReportEditRequest>()
            .With(x => x.ErrorReportStatus, ErrorReportStatus.waitingForAcceptation)
            .Create(), _fixture.Create<Guid>());

        result.Should().BeNull();
    }

    [Fact]
    public async Task EditErrorReportShouldReturnFalseWhenErrorReportIsNotEditedInRepository()
    {
        _errorReportsRepositoryMock.Setup(x => x.EditErrorReport(It.IsAny<Guid>(), It.IsAny<ErrorReportStatus>(),
            It.IsAny<string>(), It.IsAny<Guid>()))
            .ReturnsAsync(value: null);

        var result = await _errorReportsService.EditErrorReport(_fixture.Build<ErrorReportEditRequest>()
            .With(x => x.ErrorReportStatus, ErrorReportStatus.accepted)
            .Create(), _fixture.Create<Guid>());

        result.Should().BeNull();
    }

    #endregion
    #region GetErrorReportsAcceptedByAdmin

    [Fact]
    public async Task GetErrorReportsAcceptedByAdminShouldReturnErrorReportsFromRepositoryConvertedIntoDTO()
    {
        var errorReports = _fixture.Create<List<ErrorReport>>();
        _errorReportsRepositoryMock.Setup(x => x.GetErrorReportsAcceptedByAdmin(It.IsAny<Guid>(), It.IsAny<int>(), 
            It.IsAny<Expression<Func<ErrorReport, Guid>>>(), It.IsAny<bool>()))
            .ReturnsAsync(errorReports);

        var errorReportsFromService = await _errorReportsService
            .GetErrorReportsAcceptedByAdmin(_fixture.Create<Guid>(), _fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<bool>());

        errorReports.Select(x => x.ToErrorReportThatIsAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReportsFromService);
    }

    #endregion
    #region GetErrorReportsForUser

    [Fact]
    public async Task GetErrorReportsForUserShouldReturnErrorReportsFromRepositoryConvertedIntoDTO()
    {
        var errorReports = _fixture.Create<List<ErrorReport>>();
        _errorReportsRepositoryMock.Setup(x => x.GetErrorReportsForUser(It.IsAny<Guid>(), It.IsAny<int>(), 
            It.IsAny<Expression<Func<ErrorReport, Guid>>>(), It.IsAny<bool>()))
            .ReturnsAsync(errorReports);

        var errorReportsFromService = await _errorReportsService
            .GetErrorReportsForUser(_fixture.Create<Guid>(), _fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<bool>());

        errorReports.Select(x => x.ToErrorReportForUserResponse()).ToList().Should().BeEquivalentTo(errorReportsFromService);
    }

    #endregion
    #region GetErrorReportsThatAreNotAccepted

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsFromRepositoryConvertedIntoDTO()
    {
        var errorReports = _fixture.Create<List<ErrorReport>>();
        _errorReportsRepositoryMock.Setup(x => x.GetErrorReportsThatAreNotAccepted(It.IsAny<int>(), 
            It.IsAny<Expression<Func<ErrorReport, Guid>>>(), It.IsAny<bool>()))
            .ReturnsAsync(errorReports);

        var errorReportsFromService = await _errorReportsService
            .GetErrorReportsThatAreNotAccepted(_fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<bool>());

        errorReports.Select(x => x.ToErrorReportThatIsNotAcceptedResponse()).ToList().Should().BeEquivalentTo(errorReportsFromService);
    }

    #endregion
    #region GetTotalErrorReportsAcceptedByAdminCount

    [Fact]
    public async Task GetTotalErrorReportsAcceptedByAdminCountShouldReturnCountFromRepository()
    {
        long result = _fixture.Create<long>();
        _errorReportsRepositoryMock.Setup(x => x.GetTotalErrorReportsAcceptedByAdminCount(It.IsAny<Guid>()))
            .ReturnsAsync(result);

        var resultFromService = await _errorReportsService.GetTotalErrorReportsAcceptedByAdminCount(_fixture.Create<Guid>());

        resultFromService.Count.Should().Be(result);
    }

    #endregion
    #region GetTotalErrorReportsCountForUser

    [Fact]
    public async Task GetTotalErrorReportsCountForUserCountShouldReturnCountFromRepository()
    {
        long result = _fixture.Create<long>();
        _errorReportsRepositoryMock.Setup(x => x.GetTotalErrorReportsCountForUser(It.IsAny<Guid>()))
            .ReturnsAsync(result);

        var resultFromService = await _errorReportsService.GetTotalErrorReportsCountForUser(_fixture.Create<Guid>());

        resultFromService.Count.Should().Be(result);
    }

    #endregion
    #region GetTotalErrorReportsCountThatAreNotAccepted

    [Fact]
    public async Task GetTotalErrorReportsCountThatAreNotAcceptedCountShouldReturnCountFromRepository()
    {
        long result = _fixture.Create<long>();
        _errorReportsRepositoryMock.Setup(x => x.GetTotalErrorReportsCountThatAreNotAccepted())
            .ReturnsAsync(result);

        var resultFromService = await _errorReportsService.GetTotalErrorReportsCountThatAreNotAccepted();

        resultFromService.Count.Should().Be(result);
    }

    #endregion
}