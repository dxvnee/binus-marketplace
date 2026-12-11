using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BinusMarketplace.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MsUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AvatarPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailedLoginCount = table.Column<int>(type: "int", nullable: false),
                    LockoutUntil = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MsProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SellerId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsSold = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MsProducts_MsUsers_SellerId",
                        column: x => x.SellerId,
                        principalTable: "MsUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrComments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrComments_MsProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "MsProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrComments_MsUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "MsUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrNotifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipientId = table.Column<int>(type: "int", nullable: false),
                    SenderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    CommentId = table.Column<int>(type: "int", nullable: false),
                    MessagePreview = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrNotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrNotifications_MsProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "MsProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrNotifications_MsUsers_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "MsUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrNotifications_MsUsers_SenderId",
                        column: x => x.SenderId,
                        principalTable: "MsUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrProductImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrProductImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrProductImages_MsProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "MsProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MsProducts_SellerId",
                table: "MsProducts",
                column: "SellerId");

            migrationBuilder.CreateIndex(
                name: "IX_MsUsers_Username",
                table: "MsUsers",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrComments_ProductId",
                table: "TrComments",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_TrComments_UserId",
                table: "TrComments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TrNotifications_ProductId",
                table: "TrNotifications",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_TrNotifications_RecipientId",
                table: "TrNotifications",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_TrNotifications_SenderId",
                table: "TrNotifications",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductImages_ProductId",
                table: "TrProductImages",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrComments");

            migrationBuilder.DropTable(
                name: "TrNotifications");

            migrationBuilder.DropTable(
                name: "TrProductImages");

            migrationBuilder.DropTable(
                name: "MsProducts");

            migrationBuilder.DropTable(
                name: "MsUsers");
        }
    }
}
