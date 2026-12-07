using System.ComponentModel.DataAnnotations;

namespace MachinesDataAnalyzingSystem.Shared.DTO.Machines;

public class MachineAddRequest
{
    [Required]
    public string MachineName { get; set; }
}