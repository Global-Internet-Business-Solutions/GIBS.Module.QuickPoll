using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using GIBS.Module.QuickPoll.Migrations.EntityBuilders;
using GIBS.Module.QuickPoll.Repository;

namespace GIBS.Module.QuickPoll.Migrations
{
    [DbContext(typeof(QuickPollContext))]
    [Migration("GIBS.Module.QuickPoll.01.00.00.00")]
    public class InitializeModule : MultiDatabaseMigration
    {
        public InitializeModule(IDatabase database) : base(database)
        {
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var entityBuilder = new QuickPollEntityBuilder(migrationBuilder, ActiveDatabase);
            entityBuilder.Create();

            var optionEntityBuilder = new QuickPollOptionEntityBuilder(migrationBuilder, ActiveDatabase);
            optionEntityBuilder.Create();

            var voteEntityBuilder = new QuickPollVoteEntityBuilder(migrationBuilder, ActiveDatabase);
            voteEntityBuilder.Create();
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var voteEntityBuilder = new QuickPollVoteEntityBuilder(migrationBuilder, ActiveDatabase);
            voteEntityBuilder.Create();

            var optionEntityBuilder = new QuickPollOptionEntityBuilder(migrationBuilder, ActiveDatabase);
            optionEntityBuilder.Create();

            var entityBuilder = new QuickPollEntityBuilder(migrationBuilder, ActiveDatabase);
            entityBuilder.Drop();
        }
    }
}
