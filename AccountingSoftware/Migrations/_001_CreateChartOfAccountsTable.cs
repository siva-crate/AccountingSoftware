using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Migrations
{
    [Migration(1)]
    public class _001_CreateChartOfAccountsTable : Migration
    {
        // .AsCustom("VARCHAR(256)") instead of string

        //  .WithColumn("AccountID").AsInt32().ForeignKey("tableName","columnName").OnDelete(Rule.Cascade)
        public override void Up()
        {
            Create.Table("ChartOfAccounts")
                .WithColumn("AccountID").AsInt32().PrimaryKey().Identity()
                .WithColumn("AccountCode").AsInt32().NotNullable()
                .WithColumn("AccountName").AsString(100).NotNullable()
                .WithColumn("AccountType").AsString(50).NotNullable()
                .WithColumn("IsActive").AsBoolean().WithDefaultValue(true)
                .WithColumn("CreatedAt").AsDateTime().WithDefault(SystemMethods.CurrentDateTime)
                .WithColumn("OpeningBalance").AsDecimal(18, 2).WithDefaultValue(0)
                .WithColumn("Description").AsString(255).Nullable();
        }

        public override void Down()
        {
            Delete.Table("ChartOfAccounts");
        }
    }
}