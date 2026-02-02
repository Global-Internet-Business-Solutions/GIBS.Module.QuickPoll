using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;

namespace GIBS.Module.QuickPoll.Migrations.EntityBuilders
{
    public class QuickPollVoteEntityBuilder : AuditableBaseEntityBuilder<QuickPollVoteEntityBuilder>
    {
        private const string _entityTableName = "GIBSQuickPollVote";
        private readonly PrimaryKey<QuickPollVoteEntityBuilder> _primaryKey = new("PK_GIBSQuickPollVote", x => x.VoteId);
        private readonly ForeignKey<QuickPollVoteEntityBuilder> _optionForeignKey = new("FK_GIBSQuickPollVote_Option", x => x.OptionId, "GIBSQuickPollOptions", "OptionId", ReferentialAction.Cascade);
        private readonly ForeignKey<QuickPollVoteEntityBuilder> _userForeignKey = new("FK_GIBSQuickPollVote_User", x => x.UserId, "User", "UserId", ReferentialAction.NoAction);

        public QuickPollVoteEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_optionForeignKey);
            ForeignKeys.Add(_userForeignKey);
        }

        protected override QuickPollVoteEntityBuilder BuildTable(ColumnsBuilder table)
        {
            VoteId = AddAutoIncrementColumn(table, "VoteId");
            OptionId = AddIntegerColumn(table, "OptionId");
            UserId = AddIntegerColumn(table, "UserId", true);
            IPAddress = AddStringColumn(table, "IPAddress", 50, true);
            Fingerprint = AddMaxStringColumn(table, "Fingerprint");
            AddAuditableColumns(table);
            return this;
        }

        public OperationBuilder<AddColumnOperation> VoteId { get; set; }
        public OperationBuilder<AddColumnOperation> OptionId { get; set; }
        public OperationBuilder<AddColumnOperation> UserId { get; set; }
        public OperationBuilder<AddColumnOperation> IPAddress { get; set; }
        public OperationBuilder<AddColumnOperation> Fingerprint { get; set; }
    }
}