
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shifa.Infrastructure.Persistence.Migrations
{
    public partial class AddDoctorAppointmentOverlapConstraint : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                CREATE EXTENSION IF NOT EXISTS btree_gist;

                ALTER TABLE "Appointments"
                ADD CONSTRAINT "EX_Appointment_Doctor_TimeRange"
                EXCLUDE USING gist
                (
                    "DoctorId" WITH =,
                    tstzrange("StartAt", "EndAt", '[)') WITH &&
                )
                WHERE (
                    "Status" <> 4
                    AND "IsDeleted" = FALSE
                );
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                ALTER TABLE "Appointments"
                DROP CONSTRAINT IF EXISTS
                "EX_Appointment_Doctor_TimeRange";
                """);
        }
    }
}
