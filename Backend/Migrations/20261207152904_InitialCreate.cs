using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BinusMarketplace.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MsUser",
                columns: table => new
                {
                    IdUser = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailedLoginAttempts = table.Column<int>(type: "int", nullable: false),
                    LockoutEndAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Stsrc = table.Column<bool>(type: "bit", nullable: false),
                    Datein = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Userin = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Dateup = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Userup = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUser", x => x.IdUser);
                });

            migrationBuilder.CreateTable(
                name: "MsProduct",
                columns: table => new
                {
                    IdProduct = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdSeller = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsSold = table.Column<bool>(type: "bit", nullable: false),
                    SoldAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Stsrc = table.Column<bool>(type: "bit", nullable: false),
                    Datein = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Userin = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Dateup = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Userup = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsProduct", x => x.IdProduct);
                    table.ForeignKey(
                        name: "FK_MsProduct_MsUser_IdSeller",
                        column: x => x.IdSeller,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrComment",
                columns: table => new
                {
                    IdComment = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdProduct = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Stsrc = table.Column<bool>(type: "bit", nullable: false),
                    Datein = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Userin = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrComment", x => x.IdComment);
                    table.ForeignKey(
                        name: "FK_TrComment_MsProduct_IdProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrComment_MsUser_IdUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrProductImage",
                columns: table => new
                {
                    IdProductImage = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdProduct = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Stsrc = table.Column<bool>(type: "bit", nullable: false),
                    Datein = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Userin = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrProductImage", x => x.IdProductImage);
                    table.ForeignKey(
                        name: "FK_TrProductImage_MsProduct_IdProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrNotification",
                columns: table => new
                {
                    IdNotification = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdRecipient = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdSender = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdProduct = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdComment = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    MessagePreview = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    Stsrc = table.Column<bool>(type: "bit", nullable: false),
                    Datein = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Userin = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrNotification", x => x.IdNotification);
                    table.ForeignKey(
                        name: "FK_TrNotification_MsProduct_IdProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrNotification_MsUser_IdRecipient",
                        column: x => x.IdRecipient,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrNotification_MsUser_IdSender",
                        column: x => x.IdSender,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrNotification_TrComment_IdComment",
                        column: x => x.IdComment,
                        principalTable: "TrComment",
                        principalColumn: "IdComment",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MsProduct_IdSeller",
                table: "MsProduct",
                column: "IdSeller");

            migrationBuilder.CreateIndex(
                name: "IX_MsProduct_IsSold_Stsrc",
                table: "MsProduct",
                columns: new[] { "IsSold", "Stsrc" });

            migrationBuilder.CreateIndex(
                name: "IX_MsProduct_Name",
                table: "MsProduct",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_MsUser_Username",
                table: "MsUser",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrComment_IdProduct_Datein",
                table: "TrComment",
                columns: new[] { "IdProduct", "Datein" });

            migrationBuilder.CreateIndex(
                name: "IX_TrComment_IdUser",
                table: "TrComment",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrNotification_IdComment",
                table: "TrNotification",
                column: "IdComment");

            migrationBuilder.CreateIndex(
                name: "IX_TrNotification_IdProduct",
                table: "TrNotification",
                column: "IdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_TrNotification_IdRecipient_IsRead_Datein",
                table: "TrNotification",
                columns: new[] { "IdRecipient", "IsRead", "Datein" });

            migrationBuilder.CreateIndex(
                name: "IX_TrNotification_IdSender",
                table: "TrNotification",
                column: "IdSender");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductImage_IdProduct_SortOrder",
                table: "TrProductImage",
                columns: new[] { "IdProduct", "SortOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrNotification");

            migrationBuilder.DropTable(
                name: "TrProductImage");

            migrationBuilder.DropTable(
                name: "TrComment");

            migrationBuilder.DropTable(
                name: "MsProduct");

            migrationBuilder.DropTable(
                name: "MsUser");
        }
    }
}
