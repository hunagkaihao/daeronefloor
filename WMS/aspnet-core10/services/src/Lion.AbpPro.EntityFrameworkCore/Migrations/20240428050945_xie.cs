using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lion.AbpPro.Migrations
{
    public partial class xie : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Locationname",
                table: "DefaultLocation",
                newName: "LocationName");

            migrationBuilder.RenameColumn(
                name: "Locationcode",
                table: "DefaultLocation",
                newName: "LocationCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LocationName",
                table: "DefaultLocation",
                newName: "Locationname");

            migrationBuilder.RenameColumn(
                name: "LocationCode",
                table: "DefaultLocation",
                newName: "Locationcode");
        }
    }
}
