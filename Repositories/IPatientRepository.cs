using PatientService.Models;

namespace PatientService.Repositories
{
    public interface IPatientRepository
    {
        Task<Patient> AddPatientAsync(Patient patient);
        Task<Patient?> GetPatientByIdAsync(Guid patientId);
        //Task<IEnumerable<Patient>> GetAllPatientsAsync();
    }
}
