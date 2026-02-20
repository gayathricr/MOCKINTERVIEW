using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MockInterviewQ_A.Migrations.ExamCategoryDB
{
    /// <inheritdoc />
    public partial class ExamCategoryDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblExamCategory",
                columns: table => new
                {
                    examcategoryid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    examcategoryname = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblExamCategory", x => x.examcategoryid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblExamCategory");
        }
    }
}
