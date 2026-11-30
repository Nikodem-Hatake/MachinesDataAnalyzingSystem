using MachinesDataAnalyzingSystem.Shared.Enums;

namespace MachinesDataAnalyzingSystem.Shared.DTO.Accounts;

public class AccountsCountUpdate
{
    public CountUpdateStatus AdminUsersStatus { get; set; }
    public CountUpdateStatus NonAdminUsersStatus { get; set; }
}