
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagement.Migrations
{
    public partial class intialDraft : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Issues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    StudentName = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    StudentId = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    BookName = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),

                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Issues", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Issues");
        }
    }
}
