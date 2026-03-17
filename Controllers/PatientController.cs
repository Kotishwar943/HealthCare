using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PatientService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly Services.PatientService _service;
        public PatientController(Services.PatientService service)
        {
            _service = service;
        }
        [HttpPost("register")]
        public async Task<IActionResult> RegisterPatient(DTOs.PatientRegisterDto dto)
        {
            var patient = await _service.RegisterPatient(dto);
            return Ok(patient);
        }
    }
}
