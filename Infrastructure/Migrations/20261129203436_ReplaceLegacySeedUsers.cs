using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceLegacySeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Usuarios insertados por InitialCreate con la contraseña en texto plano.
            // EF no los ve porque ya no están en el modelo, por eso se borran a mano.
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2, 3 });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 1, "sysadmin@barbersoft.com", "SysAdmin", "AQAAAAIAAYagAAAAEDe5zfKZyUdO2nB6oro9T0aS+no0eT/B40Xo/KSRdh1AN5F3vyUD1yFjrYjJhqfETw==", "SysAdmin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Los usuarios viejos no se restauran a propósito: tenían la contraseña sin hashear.
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
