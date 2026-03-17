using Microsoft.EntityFrameworkCore;
using PatientService.Data;
using PatientService.Models;

namespace PatientService.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly HealthCareDbContext _context;
        public PatientRepository(HealthCareDbContext context)
        {
            _context = context;
        }
        public async Task<Patient> AddPatientAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient;
        }
        public async Task<Patient> GetPatientByIdAsync(Guid patientId)
        {
            return await _context?.Patients?.FirstOrDefaultAsync(x => x.PatientId == patientId);
        }
    }
}
