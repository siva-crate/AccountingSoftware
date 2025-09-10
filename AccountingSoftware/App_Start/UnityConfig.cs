using AccountingSoftware.Repositories.Implementations;
using AccountingSoftware.Repositories.Interfaces;
using AccountingSoftware.Services.Implementations;
using AccountingSoftware.Services.Interfaces;
using NHibernate;
using System.Web.Http;
using Unity;
using Unity.WebApi;

namespace AccountingSoftware
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();

            // Register ISession by resolving from Database.Session
            container.RegisterFactory<ISession>(c => Database.Session);

            // Repository registrations
            container.RegisterType<IChartOfAccountsRepository, ChartOfAccountsRepository>();
            container.RegisterType<IJournalEntryRepository, JournalEntryRepository>();
            container.RegisterType<IJournalEntryLineRepository, JournalEntryLineRepository>();
            container.RegisterType<ILedgerRepository, LedgerRepository>();


            // Service registrations
            container.RegisterType<IChartOfAccountsService, ChartOfAccountsService>();
            container.RegisterType<IJournalEntryService, JournalEntryService>();
            container.RegisterType<IJournalEntryLineService, JournalEntryLineService>();
            container.RegisterType<ILedgerService, LedgerService>();
            container.RegisterType<IAccountService, AccountService>();


            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }
    }
}