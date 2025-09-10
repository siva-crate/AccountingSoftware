using AccountingSoftware.Models;
using AccountingSoftware.Models.Mappings;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Mapping.ByCode;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Web;

namespace AccountingSoftware
{
   
    public static class Database
    {
        private const string SessionKey = "AccountingSoftware.Database.SessionKey";

        private static ISessionFactory _sessionFactory;


        public static ISession Session
        {
            get { return (ISession)HttpContext.Current.Items[SessionKey]; }
        }

        public static void Configue()
        {
            var config = new Configuration();

            // configure the connection string
            config.Configure();

            // add our mappings

            var mapper = new ModelMapper();
            mapper.AddMapping<ChartOfAccountsMap>();
            mapper.AddMapping<JournalEntryMap>();
            mapper.AddMapping<JournalEntryLineMap>();
            mapper.AddMapping<LedgerMap>();

            config.AddMapping(mapper.CompileMappingForAllExplicitlyAddedEntities());

            // create session factory
            _sessionFactory = config.BuildSessionFactory(); 




        }

        public static void OpenSession()
        {
            HttpContext.Current.Items[SessionKey] = _sessionFactory.OpenSession();
        }

        public static void CloseSession()
        {
            var session = HttpContext.Current.Items[SessionKey] as ISession;
            if (session != null)
            {
                session.Close();
            }
            HttpContext.Current.Items.Remove(SessionKey);   
        }


    }
}