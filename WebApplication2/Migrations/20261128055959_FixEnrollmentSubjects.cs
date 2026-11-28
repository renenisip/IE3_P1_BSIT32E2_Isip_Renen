using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IE3_P1.Migrations
{
    /// <inheritdoc />
    public partial class FixEnrollmentSubjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Subjects_Enrollments_EnrollmentId",
                table: "Subjects");

            migrationBuilder.DropIndex(
                name: "IX_Subjects_EnrollmentId",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "EnrollmentId",
                table: "Subjects");

            migrationBuilder.CreateTable(
                name: "EnrollmentSubject",
                columns: table => new
                {
                    EnrollmentId = table.Column<int>(type: "INTEGER", nullable: false),
                    SubjectsId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnrollmentSubject", x => new { x.EnrollmentId, x.SubjectsId });
                    table.ForeignKey(
                        name: "FK_EnrollmentSubject_Enrollments_EnrollmentId",
                        column: x => x.EnrollmentId,
                        principalTable: "Enrollments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EnrollmentSubject_Subjects_SubjectsId",
                        column: x => x.SubjectsId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentSubject_SubjectsId",
                table: "EnrollmentSubject",
                column: "SubjectsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnrollmentSubject");

            migrationBuilder.AddColumn<int>(
                name: "EnrollmentId",
                table: "Subjects",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_EnrollmentId",
                table: "Subjects",
                column: "EnrollmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Subjects_Enrollments_EnrollmentId",
                table: "Subjects",
                column: "EnrollmentId",
                principalTable: "Enrollments",
                principalColumn: "Id");
        }
    }
}
