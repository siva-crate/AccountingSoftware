using AccountingSoftware.Models.DTO;
using System.Collections.Generic;

namespace AccountingSoftware.Services.Interfaces
{
    public interface IChartOfAccountsService
    {
        ChartOfAccountsDTO GetAccountById(int id);
        ChartOfAccountsDTO GetAccountDetails(int accountCode);
        IList<ChartOfAccountsDTO> GetAllAccounts();
        ChartOfAccountsDTO CreateAccount(ChartOfAccountsDTO dto);
    }
}