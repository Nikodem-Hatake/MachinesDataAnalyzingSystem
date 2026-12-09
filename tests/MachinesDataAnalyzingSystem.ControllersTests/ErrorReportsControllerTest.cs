using AutoFixture;
using FluentAssertions;
using MachinesDataAnalyzingSystem.Core.Hubs;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.HubClients;
using MachinesDataAnalyzingSystem.WebAPI.Controllers;
using Microsoft.AspNetCore.SignalR;
using Moq;

namespace MachinesDataAnalyzingSystem.ControllersTests;

public class ErrorReportsControllerTest
{
    private readonly ErrorReportsController _errorReportsController;
    private readonly Mock<IHubContext<ErrorReportsForAdminHub, IErrorReportsForAdminHubClient>> _errorReportsForAdminHubMock = new();
    private readonly Mock<IHubContext<ErrorReportsForUserHub, IErrorReportsForUserHubClient>> _errorReportsForUserHubMock = new();
    private readonly Mock<IErrorReportsService> _errorReportsServiceMock = new();
    private readonly Fixture _fixture = new();

    public ErrorReportsControllerTest()
    {
        _errorReportsController = new(_errorReportsForUserHubMock.Object, _errorReportsForAdminHubMock.Object, 
            _errorReportsServiceMock.Object);
    }

    #region GetErrorReportsThatAreNotAccepted

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsFromService()
    {
        var errorReports = _fixture.Create<List<ErrorReportThatIsNotAcceptedResponse>>();
        _errorReportsServiceMock.Setup(x => x.GetErrorReportsThatAreNotAccepted(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
            .ReturnsAsync(errorReports);

        var result = await _errorReportsController.GetErrorReportsThatAreNotAccepted(_fixture.Create<int>(),
            _fixture.Create<string>(), _fixture.Create<bool>());

        result.Value.Should().BeEquivalentTo(errorReports);
    }

    #endregion
    #region GetTotalErrorReportsCountThatAreNotAccepted

    [Fact]
    public async Task GetTotalErrorReportsCountThatAreNotAcceptedShouldReturnCountFromService()
    {
        var count = _fixture.Create<ErrorReportsCountResponse>();
        _errorReportsServiceMock.Setup(x => x.GetTotalErrorReportsCountThatAreNotAccepted())
            .ReturnsAsync(count);

        var result = await _errorReportsController.GetTotalErrorReportsCountThatAreNotAccepted();

        result.Value.Should().BeEquivalentTo(count);
    }

    #endregion
}