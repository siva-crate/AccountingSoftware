using AccountingSoftware.Models;
using AccountingSoftware.Repositories.Interfaces;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Repositories.Implementations
{
    public class ChartOfAccountsRepository : IChartOfAccountsRepository
    {
        private readonly ISession _session;

        public ChartOfAccountsRepository(ISession session)
        {
            _session = session;
        }

        public ChartOfAccounts GetAccountById(int id) => _session.Get<ChartOfAccounts>(id);

        public IList<ChartOfAccounts> GetAllAccounts() =>
            _session.Query<ChartOfAccounts>().ToList();

        public ChartOfAccounts createAccount(ChartOfAccounts entity)
        {
            using (var tx = _session.BeginTransaction())
            {
                _session.Save(entity);
                tx.Commit();
                return entity; // entity.AccountID is now populated
            }
            
        }

        public ChartOfAccounts GetAccountDetails(int AccountCode)
        {
            return _session.Query<ChartOfAccounts>()
                .FirstOrDefault(a => a.AccountCode == AccountCode);
        }

        public ChartOfAccounts GetAccountByAccountName(string AccountName)
        {
            return _session.Query<ChartOfAccounts>()
                .FirstOrDefault(a => a.AccountName == AccountName);
        }
    }
}