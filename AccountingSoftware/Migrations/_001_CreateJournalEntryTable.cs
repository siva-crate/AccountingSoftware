using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Migrations
{
    [Migration(2)]
    public class _001_CreateJournalEntryTable : Migration
    {
        public override void Up()
        {
            Create.Table("JournalEntry")
                .WithColumn("JournalID").AsInt32().PrimaryKey().Identity()
                .WithColumn("JournalNo").AsString(50).NotNullable()
                .WithColumn("EntryDate").AsDateTime().NotNullable()
                .WithColumn("Description").AsString(255).Nullable()
                .WithColumn("CreatedAt").AsDateTime().WithDefault(SystemMethods.CurrentDateTime);
        }

        public override void Down()
        {
            Delete.Table("JournalEntry");
        }
    }
}