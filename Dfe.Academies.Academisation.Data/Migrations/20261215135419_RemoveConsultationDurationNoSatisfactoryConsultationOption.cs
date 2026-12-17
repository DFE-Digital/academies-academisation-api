using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dfe.Academies.Academisation.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveConsultationDurationNoSatisfactoryConsultationOption : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The stored value no longer maps to an enum member; clear it so the task can be answered again.
            migrationBuilder.Sql(
                "UPDATE [academisation].[SignificantChangeProject] " +
                "SET [ConsultationLastedMinimumThreeWeeks] = NULL " +
                "WHERE [ConsultationLastedMinimumThreeWeeks] = 'NoSatisfactoryConsultationCarriedOut'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
