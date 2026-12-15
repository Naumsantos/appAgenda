using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Agenda.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ContactMergeOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Contacts_MergedIntoContactId_UserId",
                table: "Contacts",
                columns: new[] { "MergedIntoContactId", "UserId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_Contacts_MergedIntoContactId_UserId",
                table: "Contacts",
                columns: new[] { "MergedIntoContactId", "UserId" },
                principalTable: "Contacts",
                principalColumns: new[] { "Id", "UserId" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_Contacts_MergedIntoContactId_UserId",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_MergedIntoContactId_UserId",
                table: "Contacts");
        }
    }
}
