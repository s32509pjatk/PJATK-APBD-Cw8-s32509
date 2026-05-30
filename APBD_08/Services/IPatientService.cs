using APBD_08.DTOs;

namespace APBD_08.Services
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetPatientsAsync(string? search);
        Task<(bool Success, string Message)> AssignBedAsync(string pesel, BedAssignmentRequestDto request);
    }
}