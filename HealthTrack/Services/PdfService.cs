using System;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using HealthTrack.Models;

namespace HealthTrack.Services
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateDossierPatientPdf(DossierPatient dossier, Medecin medecin, Patient patient, User medecinUser, User patientUser)
        {
            if (dossier == null)
                throw new ArgumentNullException(nameof(dossier));
            if (medecin == null)
                throw new ArgumentNullException(nameof(medecin));
            if (patient == null)
                throw new ArgumentNullException(nameof(patient));
            if (medecinUser == null)
                throw new ArgumentNullException(nameof(medecinUser));
            if (patientUser == null)
                throw new ArgumentNullException(nameof(patientUser));

            QuestPDF.Settings.License = LicenseType.Community;

            var pdfDocument = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Calibri));

                    page.Header()
                        .Row(row =>
                        {
                            row.RelativeItem().Column(column =>
                            {
                                column.Item().Text("HealthTrack").FontSize(20).Bold().FontColor(Colors.Blue.Medium);
                                column.Item().Text("Rapport Médical").FontSize(14).FontColor(Colors.Grey.Medium);
                            });

                            row.ConstantItem(100).AlignRight().Column(column =>
                            {
                                column.Item().Text($"N° Dossier: {dossier.NumeroDossier ?? "N/A"}").FontSize(10);
                                column.Item().Text($"Date: {dossier.DateConsultation:dd/MM/yyyy}").FontSize(10);
                            });
                        });

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            // Informations du patient
                            column.Item().PaddingBottom(10).Column(col =>
                            {
                                col.Item().Text("INFORMATIONS PATIENT").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                                col.Item().PaddingTop(5).Row(row =>
                                {
                                    row.ConstantItem(100).Text("Nom complet:");
                                    row.RelativeItem().Text($"{patientUser.Prenom} {patientUser.Nom}").Bold();
                                });
                                col.Item().Row(row =>
                                {
                                    row.ConstantItem(100).Text("Âge:");
                                    row.RelativeItem().Text($"{dossier.Age} ans");
                                });
                                col.Item().Row(row =>
                                {
                                    row.ConstantItem(100).Text("Sexe:");
                                    row.RelativeItem().Text(dossier.Sexe);
                                });
                                col.Item().Row(row =>
                                {
                                    row.ConstantItem(100).Text("Email:");
                                    row.RelativeItem().Text(patientUser.Email);
                                });
                                if (!string.IsNullOrEmpty(patientUser.Num_Tel))
                                {
                                    col.Item().Row(row =>
                                    {
                                        row.ConstantItem(100).Text("Téléphone:");
                                        row.RelativeItem().Text(patientUser.Num_Tel);
                                    });
                                }
                            });

                            // Informations du médecin
                            column.Item().PaddingVertical(10).Column(col =>
                            {
                                col.Item().Text("MÉDECIN CONSULTANT").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                                col.Item().PaddingTop(5).Row(row =>
                                {
                                    row.ConstantItem(100).Text("Médecin:");
                                    row.RelativeItem().Text($"Dr. {medecinUser.Prenom} {medecinUser.Nom}").Bold();
                                });
                                col.Item().Row(row =>
                                {
                                    row.ConstantItem(100).Text("Spécialité:");
                                    row.RelativeItem().Text(medecin.Specialite);
                                });
                            });

                            // Mesures physiques
                            column.Item().PaddingVertical(10).Column(col =>
                            {
                                col.Item().Text("MESURES PHYSIQUES").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                                col.Item().PaddingTop(5).Row(row =>
                                {
                                    row.ConstantItem(100).Text("Taille:");
                                    row.RelativeItem().Text($"{dossier.Taille} cm");
                                    row.ConstantItem(100).Text("Poids:");
                                    row.RelativeItem().Text($"{dossier.Poids} kg");
                                });
                                if (dossier.IMC.HasValue)
                                {
                                    col.Item().Row(row =>
                                    {
                                        row.ConstantItem(100).Text("IMC:");
                                        row.RelativeItem().Text($"{dossier.IMC.Value:F2}").Bold();
                                    });
                                }
                            });

                            // Signes vitaux
                            column.Item().PaddingVertical(10).Column(col =>
                            {
                                col.Item().Text("SIGNES VITAUX").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                                col.Item().PaddingTop(5).Row(row =>
                                {
                                    row.ConstantItem(100).Text("Tension artérielle:");
                                    row.RelativeItem().Text(dossier.TensionArterielle);
                                    row.ConstantItem(100).Text("Fréquence cardiaque:");
                                    row.RelativeItem().Text($"{dossier.FrequenceCardiaque} bpm");
                                });
                                col.Item().Row(row =>
                                {
                                    row.ConstantItem(100).Text("Température:");
                                    row.RelativeItem().Text($"{dossier.Temperature} °C");
                                });
                            });

                            // Analyses biologiques
                            if (dossier.HbA1c.HasValue || dossier.Cholesterol.HasValue)
                            {
                                column.Item().PaddingVertical(10).Column(col =>
                                {
                                    col.Item().Text("ANALYSES BIOLOGIQUES").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                                    col.Item().PaddingTop(5);
                                    if (dossier.HbA1c.HasValue)
                                    {
                                        col.Item().Row(row =>
                                        {
                                            row.ConstantItem(100).Text("HbA1c:");
                                            row.RelativeItem().Text($"{dossier.HbA1c.Value} %");
                                        });
                                    }
                                    if (dossier.Cholesterol.HasValue)
                                    {
                                        col.Item().Row(row =>
                                        {
                                            row.ConstantItem(100).Text("Cholestérol total:");
                                            row.RelativeItem().Text($"{dossier.Cholesterol.Value} mg/dL");
                                        });
                                    }
                                });
                            }

                            // Informations médicales
                            column.Item().PaddingVertical(10).Column(col =>
                            {
                                col.Item().Text("INFORMATIONS MÉDICALES").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                                col.Item().PaddingTop(5).Column(infoCol =>
                                {
                                    infoCol.Item().PaddingBottom(5).Column(allergyCol =>
                                    {
                                        allergyCol.Item().Text("Allergies:").Bold();
                                        allergyCol.Item().PaddingLeft(10).Text(dossier.Allergies);
                                    });

                                    if (!string.IsNullOrEmpty(dossier.Diagnostic))
                                    {
                                        infoCol.Item().PaddingBottom(5).Column(diagCol =>
                                        {
                                            diagCol.Item().Text("Diagnostic:").Bold();
                                            diagCol.Item().PaddingLeft(10).Text(dossier.Diagnostic);
                                        });
                                    }

                                    if (!string.IsNullOrEmpty(dossier.Traitement))
                                    {
                                        infoCol.Item().PaddingBottom(5).Column(traitCol =>
                                        {
                                            traitCol.Item().Text("Traitement prescrit:").Bold();
                                            traitCol.Item().PaddingLeft(10).Text(dossier.Traitement);
                                        });
                                    }

                                    if (!string.IsNullOrEmpty(dossier.Notes))
                                    {
                                        infoCol.Item().PaddingBottom(5).Column(notesCol =>
                                        {
                                            notesCol.Item().Text("Notes médicales:").Bold();
                                            notesCol.Item().PaddingLeft(10).Text(dossier.Notes);
                                        });
                                    }
                                });
                            });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.DefaultTextStyle(TextStyle.Default.FontSize(8).FontColor(Colors.Grey.Medium));
                            x.Span("Document généré le ");
                            x.Span($"{DateTime.UtcNow:dd/MM/yyyy à HH:mm}").Bold();
                            x.Span(" par HealthTrack");
                        });
                });
            });

            return pdfDocument.GeneratePdf();
        }
    }
}

