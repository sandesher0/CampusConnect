using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PrivateCommunityInvitesAndMemberApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CommunityMember_CommunityId",
                table: "CommunityMember");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ApprovedAt",
                table: "CommunityMember",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApprovedByUserId",
                table: "CommunityMember",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "CommunityMember",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.CreateTable(
                name: "CommunityInvite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CommunityId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    Token = table.Column<string>(type: "text", nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UsedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UsedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    UsedByMemberId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunityInvite", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommunityInvite_CommunityMember_UsedByMemberId",
                        column: x => x.UsedByMemberId,
                        principalTable: "CommunityMember",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityInvite_Community_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Community",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CommunityInvite_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityInvite_User_UsedByUserId",
                        column: x => x.UsedByUserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql("""
                UPDATE "CommunityMember"
                SET "Status" = 2,
                    "ApprovedAt" = COALESCE("ApprovedAt", "CreatedAt"),
                    "ApprovedByUserId" = COALESCE("ApprovedByUserId", "UserId")
                WHERE "DeletedAt" IS NULL
                """);

            migrationBuilder.CreateIndex(
                name: "IX_CommunityMember_ApprovedByUserId",
                table: "CommunityMember",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityMember_CommunityId_UserId",
                table: "CommunityMember",
                columns: new[] { "CommunityId", "UserId" },
                unique: true,
                filter: "\"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityInvite_CommunityId_CreatedAt",
                table: "CommunityInvite",
                columns: new[] { "CommunityId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunityInvite_CreatedBy",
                table: "CommunityInvite",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityInvite_Token",
                table: "CommunityInvite",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CommunityInvite_UsedByMemberId",
                table: "CommunityInvite",
                column: "UsedByMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityInvite_UsedByUserId",
                table: "CommunityInvite",
                column: "UsedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommunityMember_User_ApprovedByUserId",
                table: "CommunityMember",
                column: "ApprovedByUserId",
                principalTable: "User",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommunityMember_User_ApprovedByUserId",
                table: "CommunityMember");

            migrationBuilder.DropTable(
                name: "CommunityInvite");

            migrationBuilder.DropIndex(
                name: "IX_CommunityMember_ApprovedByUserId",
                table: "CommunityMember");

            migrationBuilder.DropIndex(
                name: "IX_CommunityMember_CommunityId_UserId",
                table: "CommunityMember");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "CommunityMember");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "CommunityMember");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "CommunityMember");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityMember_CommunityId",
                table: "CommunityMember",
                column: "CommunityId");
        }
    }
}
