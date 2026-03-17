using PatientService.DTOs;
using PatientService.Models;
using PatientService.Repositories;

namespace PatientService.Services
{
    public class PatientService
    {
        private readonly IPatientRepository _repository;
        public PatientService(IPatientRepository repository)
        {
            _repository = repository;
        }
        public async Task<Patient> RegisterPatient(PatientRegisterDto dto)
        {
            var patient = new Patient
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                DateOfBirth = dto.DateOfBirth
            };
            return await _repository.AddPatientAsync(patient);
        }
    }
}
