using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MockInterviewQ_A.Migrations.AddQuestionsDB
{
    /// <inheritdoc />
    public partial class AddQuestionsDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblAddQuestions",
                columns: table => new
                {
                    questionid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    questionnumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    questionlink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    questionname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    questionlevel = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblAddQuestions", x => x.questionid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblAddQuestions");
        }
    }
}
