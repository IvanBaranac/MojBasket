using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Ime = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Prezime = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Atributi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atributi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tagovi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tagovi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Takmicenja",
                columns: table => new
                {
                    Kod = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Takmicenja", x => x.Kod);
                });

            migrationBuilder.CreateTable(
                name: "Zone",
                columns: table => new
                {
                    Kod = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Cena = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zone", x => x.Kod);
                    table.CheckConstraint("CK_Zona_Cena", "Cena > 0");
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Utakmice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Domacin = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Gost = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Dvorana = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Pocetak = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TakmicenjeKod = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utakmice", x => x.Id);
                    table.CheckConstraint("CK_Utakmica_RazlicitiTimovi", "Domacin <> Gost");
                    table.ForeignKey(
                        name: "FK_Utakmice_Takmicenja_TakmicenjeKod",
                        column: x => x.TakmicenjeKod,
                        principalTable: "Takmicenja",
                        principalColumn: "Kod",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sjedista",
                columns: table => new
                {
                    Oznaka = table.Column<string>(type: "TEXT", maxLength: 4, nullable: false),
                    Red = table.Column<char>(type: "TEXT", nullable: false),
                    Broj = table.Column<int>(type: "INTEGER", nullable: false),
                    ZonaKod = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sjedista", x => x.Oznaka);
                    table.ForeignKey(
                        name: "FK_Sjedista_Zone_ZonaKod",
                        column: x => x.ZonaKod,
                        principalTable: "Zone",
                        principalColumn: "Kod",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Racuni",
                columns: table => new
                {
                    Kod = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    KorisnikId = table.Column<string>(type: "TEXT", nullable: false),
                    UtakmicaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Ukupno = table.Column<int>(type: "INTEGER", nullable: false),
                    Datum = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Racuni", x => x.Kod);
                    table.CheckConstraint("CK_Racun_Ukupno", "Ukupno > 0");
                    table.ForeignKey(
                        name: "FK_Racuni_AspNetUsers_KorisnikId",
                        column: x => x.KorisnikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Racuni_Utakmice_UtakmicaId",
                        column: x => x.UtakmicaId,
                        principalTable: "Utakmice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TagUtakmica",
                columns: table => new
                {
                    TagoviId = table.Column<int>(type: "INTEGER", nullable: false),
                    UtakmiceId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TagUtakmica", x => new { x.TagoviId, x.UtakmiceId });
                    table.ForeignKey(
                        name: "FK_TagUtakmica_Tagovi_TagoviId",
                        column: x => x.TagoviId,
                        principalTable: "Tagovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TagUtakmica_Utakmice_UtakmiceId",
                        column: x => x.UtakmiceId,
                        principalTable: "Utakmice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UtakmicaAtributi",
                columns: table => new
                {
                    UtakmicaId = table.Column<int>(type: "INTEGER", nullable: false),
                    AtributId = table.Column<int>(type: "INTEGER", nullable: false),
                    Vrednost = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UtakmicaAtributi", x => new { x.UtakmicaId, x.AtributId });
                    table.ForeignKey(
                        name: "FK_UtakmicaAtributi_Atributi_AtributId",
                        column: x => x.AtributId,
                        principalTable: "Atributi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UtakmicaAtributi_Utakmice_UtakmicaId",
                        column: x => x.UtakmicaId,
                        principalTable: "Utakmice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rezervacije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UtakmicaId = table.Column<int>(type: "INTEGER", nullable: false),
                    SjedisteOznaka = table.Column<string>(type: "TEXT", maxLength: 4, nullable: false),
                    KorisnikId = table.Column<string>(type: "TEXT", nullable: false),
                    Istice = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervacije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rezervacije_AspNetUsers_KorisnikId",
                        column: x => x.KorisnikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rezervacije_Sjedista_SjedisteOznaka",
                        column: x => x.SjedisteOznaka,
                        principalTable: "Sjedista",
                        principalColumn: "Oznaka",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rezervacije_Utakmice_UtakmicaId",
                        column: x => x.UtakmicaId,
                        principalTable: "Utakmice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Karte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RacunKod = table.Column<string>(type: "TEXT", nullable: false),
                    UtakmicaId = table.Column<int>(type: "INTEGER", nullable: false),
                    SjedisteOznaka = table.Column<string>(type: "TEXT", maxLength: 4, nullable: false),
                    Cena = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Karte", x => x.Id);
                    table.CheckConstraint("CK_Karta_Cena", "Cena > 0");
                    table.ForeignKey(
                        name: "FK_Karte_Racuni_RacunKod",
                        column: x => x.RacunKod,
                        principalTable: "Racuni",
                        principalColumn: "Kod",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Karte_Sjedista_SjedisteOznaka",
                        column: x => x.SjedisteOznaka,
                        principalTable: "Sjedista",
                        principalColumn: "Oznaka",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Karte_Utakmice_UtakmicaId",
                        column: x => x.UtakmicaId,
                        principalTable: "Utakmice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Atributi",
                columns: new[] { "Id", "Naziv" },
                values: new object[,]
                {
                    { 1, "Kolo" },
                    { 2, "Televizija" },
                    { 3, "Sudije" }
                });

            migrationBuilder.InsertData(
                table: "Tagovi",
                columns: new[] { "Id", "Naziv" },
                values: new object[,]
                {
                    { 1, "Derbi" },
                    { 2, "TV prenos" },
                    { 3, "Humanitarna" }
                });

            migrationBuilder.InsertData(
                table: "Takmicenja",
                columns: new[] { "Kod", "Naziv" },
                values: new object[,]
                {
                    { "aba", "ABA liga" },
                    { "kup", "Kup" },
                    { "prijateljska", "Prijateljska utakmica" }
                });

            migrationBuilder.InsertData(
                table: "Zone",
                columns: new[] { "Kod", "Cena", "Naziv" },
                values: new object[,]
                {
                    { "parter", 30, "Parter" },
                    { "tribina", 15, "Tribina" },
                    { "vip", 60, "VIP" }
                });

            migrationBuilder.InsertData(
                table: "Sjedista",
                columns: new[] { "Oznaka", "Broj", "Red", "ZonaKod" },
                values: new object[,]
                {
                    { "A1", 1, 'A', "vip" },
                    { "A10", 10, 'A', "vip" },
                    { "A11", 11, 'A', "vip" },
                    { "A12", 12, 'A', "vip" },
                    { "A13", 13, 'A', "vip" },
                    { "A14", 14, 'A', "vip" },
                    { "A2", 2, 'A', "vip" },
                    { "A3", 3, 'A', "vip" },
                    { "A4", 4, 'A', "vip" },
                    { "A5", 5, 'A', "vip" },
                    { "A6", 6, 'A', "vip" },
                    { "A7", 7, 'A', "vip" },
                    { "A8", 8, 'A', "vip" },
                    { "A9", 9, 'A', "vip" },
                    { "B1", 1, 'B', "vip" },
                    { "B10", 10, 'B', "vip" },
                    { "B11", 11, 'B', "vip" },
                    { "B12", 12, 'B', "vip" },
                    { "B13", 13, 'B', "vip" },
                    { "B14", 14, 'B', "vip" },
                    { "B2", 2, 'B', "vip" },
                    { "B3", 3, 'B', "vip" },
                    { "B4", 4, 'B', "vip" },
                    { "B5", 5, 'B', "vip" },
                    { "B6", 6, 'B', "vip" },
                    { "B7", 7, 'B', "vip" },
                    { "B8", 8, 'B', "vip" },
                    { "B9", 9, 'B', "vip" },
                    { "C1", 1, 'C', "parter" },
                    { "C10", 10, 'C', "parter" },
                    { "C11", 11, 'C', "parter" },
                    { "C12", 12, 'C', "parter" },
                    { "C13", 13, 'C', "parter" },
                    { "C14", 14, 'C', "parter" },
                    { "C2", 2, 'C', "parter" },
                    { "C3", 3, 'C', "parter" },
                    { "C4", 4, 'C', "parter" },
                    { "C5", 5, 'C', "parter" },
                    { "C6", 6, 'C', "parter" },
                    { "C7", 7, 'C', "parter" },
                    { "C8", 8, 'C', "parter" },
                    { "C9", 9, 'C', "parter" },
                    { "D1", 1, 'D', "parter" },
                    { "D10", 10, 'D', "parter" },
                    { "D11", 11, 'D', "parter" },
                    { "D12", 12, 'D', "parter" },
                    { "D13", 13, 'D', "parter" },
                    { "D14", 14, 'D', "parter" },
                    { "D2", 2, 'D', "parter" },
                    { "D3", 3, 'D', "parter" },
                    { "D4", 4, 'D', "parter" },
                    { "D5", 5, 'D', "parter" },
                    { "D6", 6, 'D', "parter" },
                    { "D7", 7, 'D', "parter" },
                    { "D8", 8, 'D', "parter" },
                    { "D9", 9, 'D', "parter" },
                    { "E1", 1, 'E', "parter" },
                    { "E10", 10, 'E', "parter" },
                    { "E11", 11, 'E', "parter" },
                    { "E12", 12, 'E', "parter" },
                    { "E13", 13, 'E', "parter" },
                    { "E14", 14, 'E', "parter" },
                    { "E2", 2, 'E', "parter" },
                    { "E3", 3, 'E', "parter" },
                    { "E4", 4, 'E', "parter" },
                    { "E5", 5, 'E', "parter" },
                    { "E6", 6, 'E', "parter" },
                    { "E7", 7, 'E', "parter" },
                    { "E8", 8, 'E', "parter" },
                    { "E9", 9, 'E', "parter" },
                    { "F1", 1, 'F', "tribina" },
                    { "F10", 10, 'F', "tribina" },
                    { "F11", 11, 'F', "tribina" },
                    { "F12", 12, 'F', "tribina" },
                    { "F13", 13, 'F', "tribina" },
                    { "F14", 14, 'F', "tribina" },
                    { "F2", 2, 'F', "tribina" },
                    { "F3", 3, 'F', "tribina" },
                    { "F4", 4, 'F', "tribina" },
                    { "F5", 5, 'F', "tribina" },
                    { "F6", 6, 'F', "tribina" },
                    { "F7", 7, 'F', "tribina" },
                    { "F8", 8, 'F', "tribina" },
                    { "F9", 9, 'F', "tribina" },
                    { "G1", 1, 'G', "tribina" },
                    { "G10", 10, 'G', "tribina" },
                    { "G11", 11, 'G', "tribina" },
                    { "G12", 12, 'G', "tribina" },
                    { "G13", 13, 'G', "tribina" },
                    { "G14", 14, 'G', "tribina" },
                    { "G2", 2, 'G', "tribina" },
                    { "G3", 3, 'G', "tribina" },
                    { "G4", 4, 'G', "tribina" },
                    { "G5", 5, 'G', "tribina" },
                    { "G6", 6, 'G', "tribina" },
                    { "G7", 7, 'G', "tribina" },
                    { "G8", 8, 'G', "tribina" },
                    { "G9", 9, 'G', "tribina" },
                    { "H1", 1, 'H', "tribina" },
                    { "H10", 10, 'H', "tribina" },
                    { "H11", 11, 'H', "tribina" },
                    { "H12", 12, 'H', "tribina" },
                    { "H13", 13, 'H', "tribina" },
                    { "H14", 14, 'H', "tribina" },
                    { "H2", 2, 'H', "tribina" },
                    { "H3", 3, 'H', "tribina" },
                    { "H4", 4, 'H', "tribina" },
                    { "H5", 5, 'H', "tribina" },
                    { "H6", 6, 'H', "tribina" },
                    { "H7", 7, 'H', "tribina" },
                    { "H8", 8, 'H', "tribina" },
                    { "H9", 9, 'H', "tribina" }
                });

            migrationBuilder.InsertData(
                table: "Utakmice",
                columns: new[] { "Id", "Domacin", "Dvorana", "Gost", "Pocetak", "TakmicenjeKod" },
                values: new object[,]
                {
                    { 1, "Partizan", "Beogradska arena", "Crvena zvezda", new DateTime(2027, 1, 15, 20, 30, 0, 0, DateTimeKind.Unspecified), "aba" },
                    { 2, "Igokea", "Sportska hala Laktaši", "Budućnost", new DateTime(2027, 1, 18, 19, 0, 0, 0, DateTimeKind.Unspecified), "aba" },
                    { 3, "Bosna", "Skenderija", "Cedevita Olimpija", new DateTime(2027, 1, 22, 18, 0, 0, 0, DateTimeKind.Unspecified), "kup" },
                    { 4, "FMP", "Železnik", "Zadar", new DateTime(2027, 1, 25, 17, 0, 0, 0, DateTimeKind.Unspecified), "aba" }
                });

            migrationBuilder.InsertData(
                table: "TagUtakmica",
                columns: new[] { "TagoviId", "UtakmiceId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "UtakmicaAtributi",
                columns: new[] { "AtributId", "UtakmicaId", "Vrednost" },
                values: new object[,]
                {
                    { 1, 1, "15" },
                    { 2, 1, "Arena Sport 1" },
                    { 3, 1, "Ilić, Marić, Stanić" },
                    { 1, 2, "16" },
                    { 2, 3, "Arena Sport 2" },
                    { 1, 4, "16" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Atributi_Naziv",
                table: "Atributi",
                column: "Naziv",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Karte_RacunKod",
                table: "Karte",
                column: "RacunKod");

            migrationBuilder.CreateIndex(
                name: "IX_Karte_SjedisteOznaka",
                table: "Karte",
                column: "SjedisteOznaka");

            migrationBuilder.CreateIndex(
                name: "IX_Karte_UtakmicaId_SjedisteOznaka",
                table: "Karte",
                columns: new[] { "UtakmicaId", "SjedisteOznaka" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Racuni_KorisnikId",
                table: "Racuni",
                column: "KorisnikId");

            migrationBuilder.CreateIndex(
                name: "IX_Racuni_UtakmicaId",
                table: "Racuni",
                column: "UtakmicaId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_Istice",
                table: "Rezervacije",
                column: "Istice");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_KorisnikId",
                table: "Rezervacije",
                column: "KorisnikId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_SjedisteOznaka",
                table: "Rezervacije",
                column: "SjedisteOznaka");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_UtakmicaId_SjedisteOznaka",
                table: "Rezervacije",
                columns: new[] { "UtakmicaId", "SjedisteOznaka" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sjedista_ZonaKod",
                table: "Sjedista",
                column: "ZonaKod");

            migrationBuilder.CreateIndex(
                name: "IX_Tagovi_Naziv",
                table: "Tagovi",
                column: "Naziv",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TagUtakmica_UtakmiceId",
                table: "TagUtakmica",
                column: "UtakmiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Takmicenja_Naziv",
                table: "Takmicenja",
                column: "Naziv",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UtakmicaAtributi_AtributId",
                table: "UtakmicaAtributi",
                column: "AtributId");

            migrationBuilder.CreateIndex(
                name: "IX_Utakmice_Dvorana_Pocetak",
                table: "Utakmice",
                columns: new[] { "Dvorana", "Pocetak" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Utakmice_TakmicenjeKod",
                table: "Utakmice",
                column: "TakmicenjeKod");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Karte");

            migrationBuilder.DropTable(
                name: "Rezervacije");

            migrationBuilder.DropTable(
                name: "TagUtakmica");

            migrationBuilder.DropTable(
                name: "UtakmicaAtributi");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Racuni");

            migrationBuilder.DropTable(
                name: "Sjedista");

            migrationBuilder.DropTable(
                name: "Tagovi");

            migrationBuilder.DropTable(
                name: "Atributi");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Utakmice");

            migrationBuilder.DropTable(
                name: "Zone");

            migrationBuilder.DropTable(
                name: "Takmicenja");
        }
    }
}
