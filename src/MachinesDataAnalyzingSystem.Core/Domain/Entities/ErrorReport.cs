using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace MachinesDataAnalyzingSystem.Core.Domain.Entities;

public class ErrorReport
{
    public Guid? AdminId { get; set; }
    [Length(10, 2500)]
    [Required]
    public string Description { get; set; }
    public ErrorReportStatus ErrorReportStatus { get; set; }
    [Key]
    public Guid Id { get; set; }
    public Guid MachineId { get; set; }
    [MaxLength(2500)]
    public string? MessageSendedBack { get; set; }
    public Guid UserId { get; set; }

    public ErrorReportForUserResponse ToErrorReportForUserResponse()
    {
        return new()
        {
            Description = Description,
            ErrorReportId = Id,
            ErrorReportStatus = ErrorReportStatus,
            MachineId = MachineId,
            MessageSendedBack = MessageSendedBack,
        };
    }

    public ErrorReportThatIsAcceptedResponse ToErrorReportThatIsAcceptedResponse()
    {
        return new()
        {
            Description = Description,
            ErrorReportId = Id,
            ErrorReportStatus = ErrorReportStatus,
            MachineId = MachineId,
            MessageSendedBack = MessageSendedBack,
            UserId = UserId
        };
    }

    public ErrorReportThatIsNotAcceptedResponse ToErrorReportThatIsNotAcceptedResponse()
    {
        return new()
        {
            Description = Description,
            ErrorReportId = Id,
            MachineId = MachineId,
            UserId = UserId
        };
    }
}