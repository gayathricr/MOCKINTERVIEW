using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MockInterviewQ_A.Migrations
{
    /// <inheritdoc />
    public partial class UserRegistrationDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblUserRegistration",
                columns: table => new
                {
                    userid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    userregno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userregname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    usermailid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    usermobileno = table.Column<int>(type: "int", nullable: false),
                    usercategory = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblUserRegistration", x => x.userid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblUserRegistration");
        }
    }
}
