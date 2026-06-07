using Microsoft.AspNetCore.Mvc;
using s31021_kolokwium.DTOs;
using s31021_kolokwium.Services;

namespace s31021_kolokwium.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController(
            IPatientService patientService
        ) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<List<PatientsDetailedResponse>>> GetPatients([FromQuery] string? lastName)
        {
            return await patientService.GetPatientsDetailedAsync(lastName);
        }

        [HttpPost]
        public async Task<ActionResult<PatientCreatedResponse>> GetPatients([FromBody] CreatePatientRequest data)
        {
            try
            {
                var newPatient = await patientService.CreatePatientAndAppointment(data);
                return CreatedAtAction(nameof(GetPatients), new { id = newPatient.PatientId }, newPatient);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
