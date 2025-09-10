using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Migrations
{
    [Migration(3)]
    public class _001_CreateJournalEntryLineTable : Migration
    {
        public override void Up()
        {
            Create.Table("JournalEntryLine")
                .WithColumn("LineID").AsInt32().PrimaryKey().Identity()
                .WithColumn("JournalID").AsInt32().NotNullable()
                .WithColumn("AccountID").AsInt32().NotNullable()
                .WithColumn("Debit").AsDecimal(18, 2).WithDefaultValue(0)
                .WithColumn("Credit").AsDecimal(18, 2).WithDefaultValue(0)
                .WithColumn("LF").AsString(50).Nullable()
                .WithColumn("CreatedAt").AsDateTime().WithDefault(SystemMethods.CurrentDateTime);

            // Foreign keys
            Create.ForeignKey("FK_JournalEntryLine_JournalEntry")
                .FromTable("JournalEntryLine").ForeignColumn("JournalID")
                .ToTable("JournalEntry").PrimaryColumn("JournalID");



            Create.ForeignKey("FK_JournalEntryLine_ChartOfAccounts")
                .FromTable("JournalEntryLine").ForeignColumn("AccountID")
                .ToTable("ChartOfAccounts").PrimaryColumn("AccountID");


        }

        public override void Down()
        {
            Delete.Table("JournalEntryLine");
        }
    }
}