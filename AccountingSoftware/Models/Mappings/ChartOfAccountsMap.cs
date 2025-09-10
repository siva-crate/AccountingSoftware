//using FluentNHibernate.MappingModel.ClassBased;
using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models.Mappings
{
    public class ChartOfAccountsMap : ClassMapping<ChartOfAccounts>
    {
        public ChartOfAccountsMap() {

            Table("ChartOfAccounts");

            Id(x => x.AccountID, x => x.Generator(Generators.Identity));

            // Properties
            Property(x => x.AccountCode, x =>
            {
                x.NotNullable(true);
                x.Length(6); // since range is 1000 to 999999
            });

            Property(x => x.AccountName, x =>
            {
                x.NotNullable(true);
                x.Length(100); // matches DTO validation
            });

            Property(x => x.AccountType, x =>
            {
                x.NotNullable(true);
                x.Length(50); // for values like Asset, Liability, etc.
            });

            Property(x => x.IsActive, x =>
            {
                x.NotNullable(true);
                x.Column("IsActive");
            });

            Property(x => x.OpeningBalance, x =>
            {
                x.NotNullable(true);
                x.Column("OpeningBalance");
                x.Precision(18);
                x.Scale(2); // allows decimals like money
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
        }
    }
}