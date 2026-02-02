using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;

namespace GIBS.Module.QuickPoll.Migrations.EntityBuilders
{
    public class QuickPollOptionEntityBuilder : AuditableBaseEntityBuilder<QuickPollOptionEntityBuilder>
    {
        private const string _entityTableName = "GIBSQuickPollOptions";
        private readonly PrimaryKey<QuickPollOptionEntityBuilder> _primaryKey = new("PK_GIBSQuickPollOption", x => x.OptionId);
        private readonly ForeignKey<QuickPollOptionEntityBuilder> _pollForeignKey = new("FK_GIBSQuickPollOption_QuickPoll", x => x.PollId, "GIBSQuickPoll", "PollId", ReferentialAction.Cascade);

        public QuickPollOptionEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_pollForeignKey);
        }

        protected override QuickPollOptionEntityBuilder BuildTable(ColumnsBuilder table)
        {
            OptionId = AddAutoIncrementColumn(table, "OptionId");
            PollId = AddIntegerColumn(table, "PollId");
            OptionText = AddMaxStringColumn(table, "OptionText");
            ViewOrder = AddIntegerColumn(table, "ViewOrder");
            AddAuditableColumns(table);
            return this;
        }

        public OperationBuilder<AddColumnOperation> OptionId { get; set; }
        public OperationBuilder<AddColumnOperation> PollId { get; set; }
        public OperationBuilder<AddColumnOperation> OptionText { get; set; }
        public OperationBuilder<AddColumnOperation> ViewOrder { get; set; }
    }
}