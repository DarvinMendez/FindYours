using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FindYours.Web.Migrations
{
    /// <inheritdoc />
    public partial class RelacionCasoUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UsuarioResponsableId",
                table: "CasosPersonasDesaparecidas",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_CasosPersonasDesaparecidas_UsuarioResponsableId",
                table: "CasosPersonasDesaparecidas",
                column: "UsuarioResponsableId");

            migrationBuilder.AddForeignKey(
                name: "FK_CasosPersonasDesaparecidas_AspNetUsers_UsuarioResponsableId",
                table: "CasosPersonasDesaparecidas",
                column: "UsuarioResponsableId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CasosPersonasDesaparecidas_AspNetUsers_UsuarioResponsableId",
                table: "CasosPersonasDesaparecidas");

            migrationBuilder.DropIndex(
                name: "IX_CasosPersonasDesaparecidas_UsuarioResponsableId",
                table: "CasosPersonasDesaparecidas");

            migrationBuilder.AlterColumn<string>(
                name: "UsuarioResponsableId",
                table: "CasosPersonasDesaparecidas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
