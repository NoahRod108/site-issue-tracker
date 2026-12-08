using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiteIssueTracker.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusSummaryProc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                
                CREATE OR ALTER PROCEDURE dbo.usp_GetIssueStatusSummary
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT Status, COUNT(*) AS IssueCount
                    FROM dbo.Issues
                    GROUP BY Status
                    ORDER BY Status;
                END
                
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_GetIssueStatusSummary;");
        }
    }
}
