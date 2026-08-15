using System;
using DocumentValidator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DocumentValidator.Infrastructure.Persistence.Migrations;

[DbContext(typeof(DocumentValidatorDbContext))]
[Migration("202608150001_AddDocumentModelGroups")]
public partial class AddDocumentModelGroups : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "document_model_groups",
            columns: table => new
            {
                id = table.Column<Guid>(type: "TEXT", nullable: false),
                code = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                description = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                is_active = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_document_model_groups", x => x.id));

        migrationBuilder.CreateTable(
            name: "document_model_group_memberships",
            columns: table => new
            {
                document_model_id = table.Column<Guid>(type: "TEXT", nullable: false),
                document_model_group_id = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_document_model_group_memberships", x => new { x.document_model_id, x.document_model_group_id });
                table.ForeignKey("FK_document_model_group_memberships_document_model_groups_document_model_group_id", x => x.document_model_group_id, "document_model_groups", "id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_document_model_group_memberships_document_models_document_model_id", x => x.document_model_id, "document_models", "id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(name: "IX_document_model_groups_code", table: "document_model_groups", column: "code", unique: true);
        migrationBuilder.CreateIndex(name: "IX_document_model_group_memberships_document_model_group_id", table: "document_model_group_memberships", column: "document_model_group_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "document_model_group_memberships");
        migrationBuilder.DropTable(name: "document_model_groups");
    }
}
