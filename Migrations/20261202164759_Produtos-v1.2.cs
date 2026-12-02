using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjetoFinal.Migrations
{
    /// <inheritdoc />
    public partial class Produtosv12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "TB_PRODUTOS",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "TB_PRODUTOS",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500);

            migrationBuilder.UpdateData(
                table: "TB_PRODUTOS",
                keyColumn: "Id",
                keyValue: 1,
                column: "Quantidade",
                value: 10);

            migrationBuilder.InsertData(
                table: "TB_PRODUTOS",
                columns: new[] { "Id", "DataHora_Criacao", "Descricao", "Nome", "Preco", "Quantidade", "TipoCategoria", "Ultima_Atualizacao" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Suco 100% natural de laranja, sem adição de açúcares ou conservantes", "Suco de Laranja Integral 1L", 12.5, 35, 2, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fone sem fio intra-auricular com cancelamento de ruído e estojo carregador", "Fone de Ouvido Bluetooth", 149.90000000000001, 15, 3, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Camiseta unissex 100% algodão, gola careca e corte tradicional", "Camiseta Básica Algodão", 49.899999999999999, 50, 4, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sabonete líquido hidratante com pH balanceado para limpeza diária", "Sabonete Líquido Neutro 250ml", 14.199999999999999, 40, 5, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Protetor solar toque seco com proteção UVA/UVB para todos os tipos de pele", "Protetor Solar Facial FPS 50", 64.900000000000006, 20, 6, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TB_PRODUTOS",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TB_PRODUTOS",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TB_PRODUTOS",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TB_PRODUTOS",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TB_PRODUTOS",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "TB_PRODUTOS",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "TB_PRODUTOS",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "TB_PRODUTOS",
                keyColumn: "Id",
                keyValue: 1,
                column: "Quantidade",
                value: 0);
        }
    }
}
