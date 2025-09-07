using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace C44_G01_ExamP04.Migrations
{
    /// <inheritdoc />
    public partial class Dsets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rent_Member_MemberId",
                table: "Rent");

            migrationBuilder.DropForeignKey(
                name: "FK_Rent_TapeDVD_CopyId",
                table: "Rent");

            migrationBuilder.DropForeignKey(
                name: "FK_TapeDVD_Movie_MovieId",
                table: "TapeDVD");

            migrationBuilder.DropForeignKey(
                name: "FK_TapeDVD_Supplier_SupplierId",
                table: "TapeDVD");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TapeDVD",
                table: "TapeDVD");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Supplier",
                table: "Supplier");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Rent",
                table: "Rent");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Movie",
                table: "Movie");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Member",
                table: "Member");

            migrationBuilder.RenameTable(
                name: "TapeDVD",
                newName: "TapeDVDs");

            migrationBuilder.RenameTable(
                name: "Supplier",
                newName: "Suppliers");

            migrationBuilder.RenameTable(
                name: "Rent",
                newName: "Rents");

            migrationBuilder.RenameTable(
                name: "Movie",
                newName: "Movies");

            migrationBuilder.RenameTable(
                name: "Member",
                newName: "Members");

            migrationBuilder.RenameIndex(
                name: "IX_TapeDVD_SupplierId",
                table: "TapeDVDs",
                newName: "IX_TapeDVDs_SupplierId");

            migrationBuilder.RenameIndex(
                name: "IX_TapeDVD_MovieId",
                table: "TapeDVDs",
                newName: "IX_TapeDVDs_MovieId");

            migrationBuilder.RenameIndex(
                name: "IX_Rent_MemberId",
                table: "Rents",
                newName: "IX_Rents_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_Rent_CopyId",
                table: "Rents",
                newName: "IX_Rents_CopyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TapeDVDs",
                table: "TapeDVDs",
                column: "CopyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Suppliers",
                table: "Suppliers",
                column: "SupplierId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Rents",
                table: "Rents",
                column: "RentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Movies",
                table: "Movies",
                column: "MovieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Members",
                table: "Members",
                column: "MemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rents_Members_MemberId",
                table: "Rents",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "MemberId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Rents_TapeDVDs_CopyId",
                table: "Rents",
                column: "CopyId",
                principalTable: "TapeDVDs",
                principalColumn: "CopyId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TapeDVDs_Movies_MovieId",
                table: "TapeDVDs",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TapeDVDs_Suppliers_SupplierId",
                table: "TapeDVDs",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "SupplierId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rents_Members_MemberId",
                table: "Rents");

            migrationBuilder.DropForeignKey(
                name: "FK_Rents_TapeDVDs_CopyId",
                table: "Rents");

            migrationBuilder.DropForeignKey(
                name: "FK_TapeDVDs_Movies_MovieId",
                table: "TapeDVDs");

            migrationBuilder.DropForeignKey(
                name: "FK_TapeDVDs_Suppliers_SupplierId",
                table: "TapeDVDs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TapeDVDs",
                table: "TapeDVDs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Suppliers",
                table: "Suppliers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Rents",
                table: "Rents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Movies",
                table: "Movies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Members",
                table: "Members");

            migrationBuilder.RenameTable(
                name: "TapeDVDs",
                newName: "TapeDVD");

            migrationBuilder.RenameTable(
                name: "Suppliers",
                newName: "Supplier");

            migrationBuilder.RenameTable(
                name: "Rents",
                newName: "Rent");

            migrationBuilder.RenameTable(
                name: "Movies",
                newName: "Movie");

            migrationBuilder.RenameTable(
                name: "Members",
                newName: "Member");

            migrationBuilder.RenameIndex(
                name: "IX_TapeDVDs_SupplierId",
                table: "TapeDVD",
                newName: "IX_TapeDVD_SupplierId");

            migrationBuilder.RenameIndex(
                name: "IX_TapeDVDs_MovieId",
                table: "TapeDVD",
                newName: "IX_TapeDVD_MovieId");

            migrationBuilder.RenameIndex(
                name: "IX_Rents_MemberId",
                table: "Rent",
                newName: "IX_Rent_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_Rents_CopyId",
                table: "Rent",
                newName: "IX_Rent_CopyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TapeDVD",
                table: "TapeDVD",
                column: "CopyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Supplier",
                table: "Supplier",
                column: "SupplierId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Rent",
                table: "Rent",
                column: "RentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Movie",
                table: "Movie",
                column: "MovieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Member",
                table: "Member",
                column: "MemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rent_Member_MemberId",
                table: "Rent",
                column: "MemberId",
                principalTable: "Member",
                principalColumn: "MemberId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Rent_TapeDVD_CopyId",
                table: "Rent",
                column: "CopyId",
                principalTable: "TapeDVD",
                principalColumn: "CopyId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TapeDVD_Movie_MovieId",
                table: "TapeDVD",
                column: "MovieId",
                principalTable: "Movie",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TapeDVD_Supplier_SupplierId",
                table: "TapeDVD",
                column: "SupplierId",
                principalTable: "Supplier",
                principalColumn: "SupplierId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
