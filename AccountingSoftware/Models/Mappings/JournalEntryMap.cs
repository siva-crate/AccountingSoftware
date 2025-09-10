using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AccountingSoftware.Models;

namespace AccountingSoftware.Models.Mappings
{
    public class JournalEntryMap : ClassMapping<JournalEntry>
    {
        public JournalEntryMap()
        {
            Table("JournalEntry");

            Id(x => x.JournalID, x => x.Generator(Generators.Identity));

            Property(x => x.JournalNo, x =>
            {
                x.NotNullable(true);
                x.Length(50); // matches DTO validation
            });

            Property(x => x.EntryDate, x =>
            {
                x.NotNullable(true);
                x.Column("EntryDate");
            });

            Property(x => x.Description, x =>
            {
                x.Length(250);
                x.Column("Description");
                x.NotNullable(false); // optional
            });

            Property(x => x.CreatedAt, x =>
            {
                x.NotNullable(true);
                x.Column("CreatedAt");
            });

            //Set(x => x.JournalEntryLines, cm =>
            //{
            //    cm.Key(k => k.Column("JournalID"));
            //    cm.Inverse(true);
            //    cm.Cascade(Cascade.All | Cascade.DeleteOrphans);
            //}, rel => rel.OneToMany());

            //Set(x => x.Ledgers, cm =>
            //{
            //    cm.Key(k => k.Column("JournalID"));
            //    cm.Inverse(true);
            //    cm.Cascade(Cascade.All | Cascade.DeleteOrphans);
            //}, rel => rel.OneToMany());
        }
    }
}