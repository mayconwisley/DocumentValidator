using System;
using DocumentValidator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DocumentValidator.Infrastructure.Persistence.Migrations;

[DbContext(typeof(DocumentValidatorDbContext))]
[Migration("202608130001_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "document_models", columns: table => new
        {
            id = table.Column<Guid>(type: "TEXT", nullable: false), code = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
            name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false), is_required = table.Column<bool>(type: "INTEGER", nullable: false),
            expected_occurrences = table.Column<int>(type: "INTEGER", nullable: false), content_signature = table.Column<string>(type: "TEXT", nullable: true), is_active = table.Column<bool>(type: "INTEGER", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_document_models", x => x.id));
        migrationBuilder.CreateIndex(name: "IX_document_models_code", table: "document_models", column: "code", unique: true);
    }
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable(name: "document_models");
}
