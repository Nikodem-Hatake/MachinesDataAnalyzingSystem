using MachinesDataAnalyzingSystem.Core.Domain.Identity;
using MachinesDataAnalyzingSystem.Shared.DTO.ErrorReports;
using MachinesDataAnalyzingSystem.Shared.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MachinesDataAnalyzingSystem.Core.Domain.Entities;

public class ErrorReport
{
    public Guid? AdminId { get; set; }
    [MaxLength(2500)]
    [MinLength(10)]
    [Required]
    public string Description { get; set; }
    public ErrorReportStatus ErrorReportStatus { get; set; }
    [Key]
    public Guid Id { get; set; }
    public Machine Machine { get; set; }
    [ForeignKey("Machine")]
    public Guid MachineId { get; set; }
    [MaxLength(2500)]
    public string? MessageSendedBack { get; set; }
    public ApplicationUser User { get; set; }
    [ForeignKey("User")]
    public Guid UserId { get; set; }

    public ErrorReportForUserResponse ToErrorReportForUserResponse()
    {
        return new()
        {
            Description = Description,
            ErrorReportId = Id,
            ErrorReportStatus = ErrorReportStatus,
            MachineName = Machine.Name,
            MessageSendedBack = MessageSendedBack
        };
    }

    public ErrorReportThatIsAcceptedResponse ToErrorReportThatIsAcceptedResponse()
    {
        return new()
        {
            Description = Description,
            ErrorReportId = Id,
            ErrorReportStatus = ErrorReportStatus,
            MachineName = Machine.Name,
            MessageSendedBack = MessageSendedBack,
            UserEmail = User.Email
        };
    }

    public ErrorReportThatIsNotAcceptedResponse ToErrorReportThatIsNotAcceptedResponse()
    {
        return new()
        {
            Description = Description,
            ErrorReportId = Id,
            MachineName = Machine.Name,
            UserEmail = User.Email
        };
    }
}