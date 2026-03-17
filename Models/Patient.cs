namespace PatientService.Models
{
    public class Patient
    {
        public Guid PatientId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime DateOfBirth { get; set; }



    }
}