using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MockInterviewQ_A.Migrations.MockTestDB
{
    /// <inheritdoc />
    public partial class MockTestDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblMockTest",
                columns: table => new
                {
                    mocktestid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    mocktestno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    questionnumber = table.Column<int>(type: "int", nullable: false),
                    questionname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    questionlink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    userregno = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    usermailid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    userexamdate = table.Column<DateOnly>(type: "date", nullable: false),
                    usermark = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblMockTest", x => x.mocktestid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblMockTest");
        }
    }
}
