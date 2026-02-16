using HealthTrack.Models;

namespace HealthTrack.Services
{
    public interface IPdfService
    {
        byte[] GenerateDossierPatientPdf(DossierPatient dossier, Medecin medecin, Patient patient, User medecinUser, User patientUser);
    }
}

