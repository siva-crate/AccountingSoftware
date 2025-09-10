using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Migrations
{
    [Migration(4)]
    public class _001_CreateLedgerTable : Migration
    {
        public override void Up()
        {
            Create.Table("Ledger")
                .WithColumn("LedgerID").AsInt32().PrimaryKey().Identity()
                .WithColumn("AccountID").AsInt32().NotNullable()
                .WithColumn("JournalID").AsInt32().NotNullable()
                .WithColumn("EntryDate").AsDateTime().NotNullable()
                .WithColumn("Debit").AsDecimal(18, 2).WithDefaultValue(0)
                .WithColumn("Credit").AsDecimal(18, 2).WithDefaultValue(0)
                .WithColumn("RunningBalance").AsDecimal(18, 2).WithDefaultValue(0);

            // Foreign keys
            Create.ForeignKey("FK_Ledger_ChartOfAccounts")
                .FromTable("Ledger").ForeignColumn("AccountID")
                .ToTable("ChartOfAccounts").PrimaryColumn("AccountID");

            Create.ForeignKey("FK_Ledger_JournalEntry")
                .FromTable("Ledger").ForeignColumn("JournalID")
                .ToTable("JournalEntry").PrimaryColumn("JournalID");
        }

        public override void Down()
        {
            Delete.Table("Ledger");
        }
    }
}