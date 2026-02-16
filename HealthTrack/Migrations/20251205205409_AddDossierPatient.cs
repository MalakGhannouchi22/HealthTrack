using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddDossierPatient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DossiersPatients",
                columns: table => new
                {
                    DossierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RendezVousID = table.Column<int>(type: "int", nullable: false),
                    MedecinID = table.Column<int>(type: "int", nullable: false),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    NomComplet = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NumeroDossier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Sexe = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateConsultation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Taille = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Poids = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    IMC = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    TensionArterielle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FrequenceCardiaque = table.Column<int>(type: "int", nullable: false),
                    Temperature = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    HbA1c = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    Cholesterol = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: true),
                    Allergies = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Diagnostic = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Traitement = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DateAjout = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DossiersPatients", x => x.DossierID);
                    table.ForeignKey(
                        name: "FK_DossiersPatients_RendezVous_RendezVousID",
                        column: x => x.RendezVousID,
                        principalTable: "RendezVous",
                        principalColumn: "RendezVousID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DossiersPatients_Medecins_MedecinID",
                        column: x => x.MedecinID,
                        principalTable: "Medecins",
                        principalColumn: "MedecinID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DossiersPatients_Patients_PatientID",
                        column: x => x.PatientID,
                        principalTable: "Patients",
                        principalColumn: "PatientID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DossiersPatients_MedecinID",
                table: "DossiersPatients",
                column: "MedecinID");

            migrationBuilder.CreateIndex(
                name: "IX_DossiersPatients_PatientID",
                table: "DossiersPatients",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_DossiersPatients_RendezVousID",
                table: "DossiersPatients",
                column: "RendezVousID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DossiersPatients_RendezVousID",
                table: "DossiersPatients");

            migrationBuilder.DropIndex(
                name: "IX_DossiersPatients_PatientID",
                table: "DossiersPatients");

            migrationBuilder.DropIndex(
                name: "IX_DossiersPatients_MedecinID",
                table: "DossiersPatients");

            migrationBuilder.DropTable(
                name: "DossiersPatients");
        }
    }
}
