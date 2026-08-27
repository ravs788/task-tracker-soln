using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Api.Migrations
{
    /// <inheritdoc />
    public partial class BackfillEnumValues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE taskItems SET Priority = 'Medium' WHERE Priority IS NULL OR TRIM(Priority) = '';");
            migrationBuilder.Sql("UPDATE taskItems SET Status = 'Todo' WHERE Status IS NULL OR TRIM(Status) = '';");

            migrationBuilder.Sql("UPDATE taskItems SET Status = 'In Progress' WHERE Status = 'InProgress';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
