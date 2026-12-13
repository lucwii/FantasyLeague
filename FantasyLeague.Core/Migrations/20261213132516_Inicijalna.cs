using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyLeague.Core.Migrations
{
    /// <inheritdoc />
    public partial class Inicijalna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Igraci",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Prezime = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Klub = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Pozicija = table.Column<int>(type: "INTEGER", nullable: false),
                    Cena = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Igraci", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kola",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Broj = table.Column<int>(type: "INTEGER", nullable: false),
                    Datum = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kola", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Korisnici",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KorisnickoIme = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LozinkaHash = table.Column<string>(type: "TEXT", nullable: false),
                    Uloga = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Korisnici", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lige",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Budzet = table.Column<double>(type: "REAL", nullable: false),
                    SistemBodovanja = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lige", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ucinci",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IgracId = table.Column<int>(type: "INTEGER", nullable: false),
                    KoloId = table.Column<int>(type: "INTEGER", nullable: false),
                    Minuti = table.Column<int>(type: "INTEGER", nullable: false),
                    Golovi = table.Column<int>(type: "INTEGER", nullable: false),
                    Asistencije = table.Column<int>(type: "INTEGER", nullable: false),
                    CistaMreza = table.Column<bool>(type: "INTEGER", nullable: false),
                    ZutiKartoni = table.Column<int>(type: "INTEGER", nullable: false),
                    CrveniKarton = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ucinci", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ucinci_Igraci_IgracId",
                        column: x => x.IgracId,
                        principalTable: "Igraci",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ucinci_Kola_KoloId",
                        column: x => x.KoloId,
                        principalTable: "Kola",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FantasyTimovi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    KorisnikId = table.Column<int>(type: "INTEGER", nullable: false),
                    LigaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FantasyTimovi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FantasyTimovi_Korisnici_KorisnikId",
                        column: x => x.KorisnikId,
                        principalTable: "Korisnici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FantasyTimovi_Lige_LigaId",
                        column: x => x.LigaId,
                        principalTable: "Lige",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SastavStavke",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FantasyTimId = table.Column<int>(type: "INTEGER", nullable: false),
                    IgracId = table.Column<int>(type: "INTEGER", nullable: false),
                    JeKapiten = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SastavStavke", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SastavStavke_FantasyTimovi_FantasyTimId",
                        column: x => x.FantasyTimId,
                        principalTable: "FantasyTimovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SastavStavke_Igraci_IgracId",
                        column: x => x.IgracId,
                        principalTable: "Igraci",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FantasyTimovi_KorisnikId",
                table: "FantasyTimovi",
                column: "KorisnikId");

            migrationBuilder.CreateIndex(
                name: "IX_FantasyTimovi_LigaId",
                table: "FantasyTimovi",
                column: "LigaId");

            migrationBuilder.CreateIndex(
                name: "IX_Kola_Broj",
                table: "Kola",
                column: "Broj",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Korisnici_KorisnickoIme",
                table: "Korisnici",
                column: "KorisnickoIme",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SastavStavke_FantasyTimId_IgracId",
                table: "SastavStavke",
                columns: new[] { "FantasyTimId", "IgracId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SastavStavke_IgracId",
                table: "SastavStavke",
                column: "IgracId");

            migrationBuilder.CreateIndex(
                name: "IX_Ucinci_IgracId_KoloId",
                table: "Ucinci",
                columns: new[] { "IgracId", "KoloId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ucinci_KoloId",
                table: "Ucinci",
                column: "KoloId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SastavStavke");

            migrationBuilder.DropTable(
                name: "Ucinci");

            migrationBuilder.DropTable(
                name: "FantasyTimovi");

            migrationBuilder.DropTable(
                name: "Igraci");

            migrationBuilder.DropTable(
                name: "Kola");

            migrationBuilder.DropTable(
                name: "Korisnici");

            migrationBuilder.DropTable(
                name: "Lige");
        }
    }
}
