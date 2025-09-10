using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AccountingSoftware.Models;

namespace AccountingSoftware.Models.Mappings
{
    public class LedgerMap : ClassMapping<Ledger>
    {
        public LedgerMap()
        {
            Table("Ledger");

            Id(x => x.LedgerID, x => x.Generator(Generators.Identity));

            Property(x => x.EntryDate, x =>
            {
                x.NotNullable(true);
            });

            // Map primitive properties for FKs
            Property(x => x.JournalID, m => {
                m.Column("JournalID");
                m.NotNullable(true);
            });

            Property(x => x.AccountID, m => {
                m.Column("AccountID");
                m.NotNullable(true);
            });

            Property(x => x.Debit, x =>
            {
                x.NotNullable(true);
                x.Precision(18);
                x.Scale(2);
            });

            Property(x => x.Credit, x =>
            {
                x.NotNullable(true);
                x.Precision(18);
                x.Scale(2);
            });

            Property(x => x.RunningBalance, x =>
            {
                x.NotNullable(true);
                x.Precision(18);
                x.Scale(2);
            });

            //ManyToOne(x => x.Account, m =>
            //{
            //    m.Column("AccountID");
            //    m.NotNullable(true);
            //});

            //ManyToOne(x => x.JournalEntry, m =>
            //{
            //    m.Column("JournalID");
            //    m.NotNullable(true);
            //});
        }
    }
}