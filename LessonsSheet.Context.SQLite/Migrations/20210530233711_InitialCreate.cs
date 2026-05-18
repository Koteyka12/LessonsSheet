using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LessonsSheet.Context.SQLite.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cabinets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ShortName = table.Column<string>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cabinets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Disciplines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disciplines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ShortName = table.Column<string>(type: "TEXT", nullable: false),
                    Course = table.Column<int>(type: "INTEGER", nullable: false),
                    Specialization = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sheets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    DateStart = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsEven = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsReplaced = table.Column<bool>(type: "INTEGER", nullable: false),
                    ActualEditDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sheets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teachers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LessonData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    DisciplineId = table.Column<Guid>(type: "TEXT", nullable: true),
                    TeacherId = table.Column<Guid>(type: "TEXT", nullable: true),
                    CabinetId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LessonData_Cabinets_CabinetId",
                        column: x => x.CabinetId,
                        principalTable: "Cabinets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LessonData_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LessonData_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EditLessons",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SheetId = table.Column<Guid>(type: "TEXT", nullable: false),
                    WeekDayIndex = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    GroupId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LessonDataId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EditLessons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EditLessons_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EditLessons_LessonData_LessonDataId",
                        column: x => x.LessonDataId,
                        principalTable: "LessonData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EditLessons_Sheets_SheetId",
                        column: x => x.SheetId,
                        principalTable: "Sheets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EditReplaces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ReplaceGroup = table.Column<int>(type: "INTEGER", nullable: false),
                    EditLessonId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LessonDataId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EditReplaces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EditReplaces_EditLessons_EditLessonId",
                        column: x => x.EditLessonId,
                        principalTable: "EditLessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EditReplaces_LessonData_LessonDataId",
                        column: x => x.LessonDataId,
                        principalTable: "LessonData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EditClovens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    EditLessonId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LessonDataId = table.Column<Guid>(type: "TEXT", nullable: false),
                    EditReplaceId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EditClovens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EditClovens_EditLessons_EditLessonId",
                        column: x => x.EditLessonId,
                        principalTable: "EditLessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EditClovens_EditReplaces_EditReplaceId",
                        column: x => x.EditReplaceId,
                        principalTable: "EditReplaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EditClovens_LessonData_LessonDataId",
                        column: x => x.LessonDataId,
                        principalTable: "LessonData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EditClovens_EditLessonId",
                table: "EditClovens",
                column: "EditLessonId");

            migrationBuilder.CreateIndex(
                name: "IX_EditClovens_EditReplaceId",
                table: "EditClovens",
                column: "EditReplaceId");

            migrationBuilder.CreateIndex(
                name: "IX_EditClovens_LessonDataId",
                table: "EditClovens",
                column: "LessonDataId");

            migrationBuilder.CreateIndex(
                name: "IX_EditLessons_GroupId",
                table: "EditLessons",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_EditLessons_LessonDataId",
                table: "EditLessons",
                column: "LessonDataId");

            migrationBuilder.CreateIndex(
                name: "IX_EditLessons_SheetId",
                table: "EditLessons",
                column: "SheetId");

            migrationBuilder.CreateIndex(
                name: "IX_EditReplaces_EditLessonId",
                table: "EditReplaces",
                column: "EditLessonId");

            migrationBuilder.CreateIndex(
                name: "IX_EditReplaces_LessonDataId",
                table: "EditReplaces",
                column: "LessonDataId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonData_CabinetId",
                table: "LessonData",
                column: "CabinetId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonData_DisciplineId",
                table: "LessonData",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonData_TeacherId",
                table: "LessonData",
                column: "TeacherId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EditClovens");

            migrationBuilder.DropTable(
                name: "EditReplaces");

            migrationBuilder.DropTable(
                name: "EditLessons");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "LessonData");

            migrationBuilder.DropTable(
                name: "Sheets");

            migrationBuilder.DropTable(
                name: "Cabinets");

            migrationBuilder.DropTable(
                name: "Disciplines");

            migrationBuilder.DropTable(
                name: "Teachers");
        }
    }
}
