using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AccountingSoftware.Models;
using NHibernate.Mapping;

namespace AccountingSoftware.Models.Mappings
{
    public class JournalEntryLineMap : ClassMapping<JournalEntryLine>
    {
        public JournalEntryLineMap()
        {
            Table("JournalEntryLine");

            Id(x => x.LineID, x => x.Generator(Generators.Identity));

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

            Property(x => x.LF, x =>
            {
                x.Length(50);
                x.NotNullable(false); // optional
            });

            Property(x => x.CreatedAt, x =>
            {
                x.NotNullable(true);
            });

            //Property(x => x.JournalID, m => {
            //    m.Column("JournalID");
            //    m.NotNullable(true);
            //});

            //Property(x => x.AccountID, m => {
            //    m.Column("AccountID");
            //    m.NotNullable(true);
            //});

            //ManyToOne(x => x.JournalEntry, m =>
            //{
                
            //    m.Column("JournalID");
            //    m.NotNullable(false);
            //});

            //ManyToOne(x => x.ChartOfAccounts, m =>
            //{
            //    m.Column("AccountID");
            //    m.NotNullable(false);
            //});



        }
    }
}