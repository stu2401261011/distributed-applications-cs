using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixPrimaryKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Athletes_Belts_BeltId",
                table: "Athletes");

            migrationBuilder.DropForeignKey(
                name: "FK_CompetitionResults_Athletes_AthleteId",
                table: "CompetitionResults");

            migrationBuilder.DropForeignKey(
                name: "FK_CompetitionResults_Competitions_CompetitionId",
                table: "CompetitionResults");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_Coaches_CoachId",
                table: "TrainingSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrainingSessions",
                table: "TrainingSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Competitions",
                table: "Competitions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Coaches",
                table: "Coaches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Belts",
                table: "Belts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Athletes",
                table: "Athletes");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "TrainingSessions");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TrainingSessions",
                newName: "SessionId");

            migrationBuilder.DropColumn(
                name: "CompetitionId",
                table: "Competitions");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Competitions",
                newName: "CompetitionId");

            migrationBuilder.DropColumn(
                name: "CoachId",
                table: "Coaches");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Coaches",
                newName: "CoachId");

            migrationBuilder.DropColumn(
                name: "BeltId",
                table: "Belts");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Belts",
                newName: "BeltId");

            migrationBuilder.DropColumn(
                name: "AthleteId",
                table: "Athletes");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Athletes",
                newName: "AthleteId");


            migrationBuilder.AddPrimaryKey(
                name: "PK_TrainingSessions",
                table: "TrainingSessions",
                column: "SessionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Competitions",
                table: "Competitions",
                column: "CompetitionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Coaches",
                table: "Coaches",
                column: "CoachId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Belts",
                table: "Belts",
                column: "BeltId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Athletes",
                table: "Athletes",
                column: "AthleteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Athletes_Belts_BeltId",
                table: "Athletes",
                column: "BeltId",
                principalTable: "Belts",
                principalColumn: "BeltId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompetitionResults_Athletes_AthleteId",
                table: "CompetitionResults",
                column: "AthleteId",
                principalTable: "Athletes",
                principalColumn: "AthleteId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompetitionResults_Competitions_CompetitionId",
                table: "CompetitionResults",
                column: "CompetitionId",
                principalTable: "Competitions",
                principalColumn: "CompetitionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_Coaches_CoachId",
                table: "TrainingSessions",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "CoachId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Athletes_Belts_BeltId",
                table: "Athletes");

            migrationBuilder.DropForeignKey(
                name: "FK_CompetitionResults_Athletes_AthleteId",
                table: "CompetitionResults");

            migrationBuilder.DropForeignKey(
                name: "FK_CompetitionResults_Competitions_CompetitionId",
                table: "CompetitionResults");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_Coaches_CoachId",
                table: "TrainingSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrainingSessions",
                table: "TrainingSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Competitions",
                table: "Competitions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Coaches",
                table: "Coaches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Belts",
                table: "Belts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Athletes",
                table: "Athletes");


            migrationBuilder.RenameColumn(
                name: "SessionId",
                table: "TrainingSessions",
                newName: "Id");

            migrationBuilder.AddColumn<int>(
                name: "SessionId",
                table: "TrainingSessions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.RenameColumn(
                name: "CompetitionId",
                table: "Competitions",
                newName: "Id");

            migrationBuilder.AddColumn<int>(
                name: "CompetitionId",
                table: "Competitions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.RenameColumn(
                name: "CoachId",
                table: "Coaches",
                newName: "Id");

            migrationBuilder.AddColumn<int>(
                name: "CoachId",
                table: "Coaches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.RenameColumn(
                name: "BeltId",
                table: "Belts",
                newName: "Id");

            migrationBuilder.AddColumn<int>(
                name: "BeltId",
                table: "Belts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.RenameColumn(
                name: "AthleteId",
                table: "Athletes",
                newName: "Id");

            migrationBuilder.AddColumn<int>(
                name: "AthleteId",
                table: "Athletes",
                type: "int",
                nullable: false,
                defaultValue: 0);


            migrationBuilder.AddPrimaryKey(
                name: "PK_TrainingSessions",
                table: "TrainingSessions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Competitions",
                table: "Competitions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Coaches",
                table: "Coaches",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Belts",
                table: "Belts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Athletes",
                table: "Athletes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Athletes_Belts_BeltId",
                table: "Athletes",
                column: "BeltId",
                principalTable: "Belts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompetitionResults_Athletes_AthleteId",
                table: "CompetitionResults",
                column: "AthleteId",
                principalTable: "Athletes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompetitionResults_Competitions_CompetitionId",
                table: "CompetitionResults",
                column: "CompetitionId",
                principalTable: "Competitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_Coaches_CoachId",
                table: "TrainingSessions",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}