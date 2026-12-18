using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sports_api.Migrations
{
    /// <inheritdoc />
    public partial class AddDesignFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Sports",
                type: "text",
                nullable: false,
                defaultValue: "");

            // Backfill slugs for existing sports ("Soccer" -> "soccer", "Beach Volley" -> "beach-volley")
            migrationBuilder.Sql("UPDATE \"Sports\" SET \"Slug\" = lower(replace(trim(\"Name\"), ' ', '-'));");

            migrationBuilder.AddColumn<int>(
                name: "CardColor",
                table: "MatchEvents",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "MatchEvents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartedAt",
                table: "Matches",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Venue",
                table: "Matches",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "Leagues",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxPlayersPerTeam",
                table: "Leagues",
                type: "integer",
                nullable: false,
                defaultValue: 15);

            migrationBuilder.AddColumn<int>(
                name: "MaxTeams",
                table: "Leagues",
                type: "integer",
                nullable: false,
                defaultValue: 16);

            migrationBuilder.AddColumn<Guid>(
                name: "MatchId",
                table: "Conversations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReadAt",
                table: "ChatMessages",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_MatchId",
                table: "Conversations",
                column: "MatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Matches_MatchId",
                table: "Conversations",
                column: "MatchId",
                principalTable: "Matches",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Matches_MatchId",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_MatchId",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Sports");

            migrationBuilder.DropColumn(
                name: "CardColor",
                table: "MatchEvents");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "MatchEvents");

            migrationBuilder.DropColumn(
                name: "StartedAt",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "Venue",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "Leagues");

            migrationBuilder.DropColumn(
                name: "MaxPlayersPerTeam",
                table: "Leagues");

            migrationBuilder.DropColumn(
                name: "MaxTeams",
                table: "Leagues");

            migrationBuilder.DropColumn(
                name: "MatchId",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "ReadAt",
                table: "ChatMessages");
        }
    }
}
