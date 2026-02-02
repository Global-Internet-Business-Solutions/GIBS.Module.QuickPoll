using GIBS.Module.QuickPoll.Repository;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using System;

namespace GIBS.Module.QuickPoll.Migrations
{
    //    internal class _01000100_AddStartTime_EndTime
    //    {
    //    }
    //}
    [DbContext(typeof(QuickPollContext))]
    [Migration("GIBS.Module.QuickPoll.01.00.01.00")]
    public class AddStartTime_EndTime : MultiDatabaseMigration
    {
        public AddStartTime_EndTime(IDatabase database) : base(database)
        {
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime> (
               name: "StartDateTime",
               table: "GIBSQuickPoll",
               type: "datetime2", // Specifies the database type (SQL Server uses datetime2 by default)
                nullable: true // Set to true if the column can be null
               );

            migrationBuilder.AddColumn<DateTime>(
               name: "EndDateTime",
               table: "GIBSQuickPoll",
               type: "datetime2", // Specifies the database type (SQL Server uses datetime2 by default)
                nullable: true // Set to true if the column can be null

                 );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StartDateTime",
               table: "GIBSQuickPoll");

            migrationBuilder.DropColumn(
                name: "EndDateTime",
                table: "GIBSQuickPoll");
        }
    }
}