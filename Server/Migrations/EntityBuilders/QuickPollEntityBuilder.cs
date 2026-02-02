using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;

namespace GIBS.Module.QuickPoll.Migrations.EntityBuilders
{
    public class QuickPollEntityBuilder : AuditableBaseEntityBuilder<QuickPollEntityBuilder>
    {
        private const string _entityTableName = "GIBSQuickPoll";
        private readonly PrimaryKey<QuickPollEntityBuilder> _primaryKey = new("PK_GIBSQuickPoll", x => x.PollId);
        private readonly ForeignKey<QuickPollEntityBuilder> _moduleForeignKey = new("FK_GIBSQuickPoll_Module", x => x.ModuleId, "Module", "ModuleId", ReferentialAction.Cascade);

        public QuickPollEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_moduleForeignKey);
        }

        protected override QuickPollEntityBuilder BuildTable(ColumnsBuilder table)
        {
            PollId = AddAutoIncrementColumn(table, "PollId");
            ModuleId = AddIntegerColumn(table, "ModuleId");
            Name = AddMaxStringColumn(table, "Name");
            Question = AddMaxStringColumn(table, "Question");
            IsActive = AddBooleanColumn(table, "IsActive");
            AllowAnonymous = AddBooleanColumn(table, "AllowAnonymous");
            AddAuditableColumns(table);
            return this;
        }

        public OperationBuilder<AddColumnOperation> PollId { get; set; }
        public OperationBuilder<AddColumnOperation> ModuleId { get; set; }
        public OperationBuilder<AddColumnOperation> Name { get; set; }
        public OperationBuilder<AddColumnOperation> Question { get; set; }
        public OperationBuilder<AddColumnOperation> IsActive { get; set; }
        public OperationBuilder<AddColumnOperation> AllowAnonymous { get; set; }
    }
}
