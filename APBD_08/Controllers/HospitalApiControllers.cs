using Microsoft.AspNetCore.Mvc;
using APBD_08.DTOs;
using APBD_08.Services;

namespace APBD_08.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HospitalApiControllers  : ControllerBase
    {
        private readonly IPatientService _service;

        public HospitalApiControllers(IPatientService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetPatients([FromQuery] string? search)
            => Ok(await _service.GetPatientsAsync(search));

        [HttpPost("{pesel}/bedassignments")]
        public async Task<IActionResult> AssignBed(string pesel, [FromBody] BedAssignmentRequestDto request)
        {
            var result = await _service.AssignBedAsync(pesel, request);
            
            if (!result.Success)
            {
                if (result.Message.Contains("nie istnieje")) return NotFound(result.Message);
                if (result.Message.Contains("Nie znaleziono") || result.Message.Contains("Brak wolnego"))
                    return NotFound(result.Message);
                return BadRequest(result.Message);
            }

            return StatusCode(StatusCodes.Status201Created, new { message = result.Message });
        }
    }
}