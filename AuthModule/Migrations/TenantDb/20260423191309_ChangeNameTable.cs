using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthModule.Migrations.TenantDb
{
    /// <inheritdoc />
    public partial class ChangeNameTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ConnectionString",
                table: "Tenants",
                newName: "DataBaseName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DataBaseName",
                table: "Tenants",
                newName: "ConnectionString");
        }
    }
}
