using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProjectAPI_WyattGriffith.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "videogameinfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Platform = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Developer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_videogameinfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "wyattinfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CollegeProgram = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FavoriteMajorCourse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FavoriteElectiveCourse = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wyattinfo", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "videogameinfo",
                columns: new[] { "Id", "Developer", "Genre", "Platform", "ReleaseYear", "Title" },
                values: new object[] { 1, "Nintendo EPD", "Action-adventure", "Nintendo Switch", 2017, "The Legend of Zelda: Breath of the Wild" });

            migrationBuilder.InsertData(
                table: "wyattinfo",
                columns: new[] { "Id", "CollegeProgram", "FavoriteElectiveCourse", "FavoriteMajorCourse", "Name", "Year" },
                values: new object[] { 1, "Information Technology", "Solar System", "Programming II", "Wyatt Griffith", "Sophomore" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "videogameinfo");

            migrationBuilder.DropTable(
                name: "wyattinfo");
        }
    }
}
