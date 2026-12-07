using AutoFixture;
using FluentAssertions;
using MachinesDataAnalyzingSystem.Core.Domain.Identity;
using MachinesDataAnalyzingSystem.Core.ServiceContracts;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.WebAPI.Controllers;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace MachinesDataAnalyzingSystem.ControllersTests;

public class ErrorReportsControllerTest
{
    private readonly ErrorReportsController _errorReportsController;
    private readonly Mock<IErrorReportsService> _errorReportsServiceMock = new();
    private readonly Fixture _fixture = new();
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;

    public ErrorReportsControllerTest()
    {
        _userManagerMock = new(new Mock<IUserStore<ApplicationUser>>().Object,
            null, new Mock<IPasswordHasher<ApplicationUser>>().Object,
            new List<IUserValidator<ApplicationUser>> { new UserValidator<ApplicationUser>() },
            new List<IPasswordValidator<ApplicationUser>> { new PasswordValidator<ApplicationUser>() },
            null, null, null, null);
        _errorReportsController = new(_errorReportsServiceMock.Object, _userManagerMock.Object);
    }

    #region GetErrorReportsThatAreNotAccepted

    [Fact]
    public async Task GetErrorReportsThatAreNotAcceptedShouldReturnErrorReportsFromService()
    {
        var errorReports = _fixture.Create<List<ErrorReportThatIsNotAcceptedResponse>>();
        _errorReportsServiceMock.Setup(x => x.GetErrorReportsThatAreNotAccepted(It.IsAny<int>()))
            .ReturnsAsync(errorReports);

        var result = await _errorReportsController.GetErrorReportsThatAreNotAccepted(_fixture.Create<int>());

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