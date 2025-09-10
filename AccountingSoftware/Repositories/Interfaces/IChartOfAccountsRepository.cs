using AccountingSoftware.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSoftware.Repositories.Interfaces
{
    public interface IChartOfAccountsRepository
    {
        ChartOfAccounts GetAccountById(int id);

        ChartOfAccounts GetAccountDetails(int AccountCode);
        IList<ChartOfAccounts> GetAllAccounts();
        ChartOfAccounts createAccount(ChartOfAccounts entity);

        ChartOfAccounts GetAccountByAccountName(string AccountName);
        
    }
}
